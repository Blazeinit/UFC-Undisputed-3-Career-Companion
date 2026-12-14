using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;

namespace UFC3Editor;

/// <summary>
/// A roster fighter's 3D model and textures, read from DAT\chara\NNN\NNN.pac.
/// The pac starts with a table of 32-byte records (16-byte name, type, size, offset). "ymx" records are Yuke's YOBJ
/// models ("JBOY", big-endian, offsets counted from byte 8) and the "tex" record holds the DDS textures. Either may
/// be zlib-compressed ("YZLI").
/// </summary>
internal sealed class FighterModel
{
	/// <summary>One mesh with a single material.</summary>
	internal sealed class Part
	{
		internal string Material;

		internal int Count;

		/// <summary>Position then normal, six floats per vertex. Y points down; the fighter faces -Z.</summary>
		internal float[] Vertices;

		/// <summary>Texture coordinates, two floats per vertex.</summary>
		internal float[] Coordinates;

		/// <summary>Up to five bones per vertex, -1 for none.</summary>
		internal int[] Bones;

		internal float[] Weights;

		internal readonly List<int> Triangles = new List<int>();

		internal Skeleton Skeleton;
	}

	internal sealed class Skeleton
	{
		internal readonly List<string> Names = new List<string>();

		internal readonly List<int> Parents = new List<int>();

		/// <summary>Where each bone starts, in model space.</summary>
		internal readonly List<double[]> Joints = new List<double[]>();
	}

	internal const int BonesPerVertex = 5;

	private const int Base = 8;

	internal readonly List<Part> Parts = new List<Part>();

	private readonly Dictionary<string, Func<Pixels>> textures = new Dictionary<string, Func<Pixels>>();

	private readonly Dictionary<string, Pixels> decoded = new Dictionary<string, Pixels>();

	internal FighterModel(byte[] pac)
	{
		for (int i = 32; i + 12 <= Math.Min(pac.Length, 1024); i += 4)
		{
			string type = Binary.Name(pac, i, 4);
			if (type != "ymx" && type != "tex")
			{
				continue;
			}
			byte[] content = Open(pac, (int)Binary.U32(pac, i + 8), (int)Binary.U32(pac, i + 4));
			if (content == null)
			{
				continue;
			}
			if (type == "ymx")
			{
				ReadModel(content);
			}
			else
			{
				ListTextures(content);
			}
		}
		Binary.Require(Parts.Count > 0, "This fighter's model can't be read.");
	}

	/// <summary>A record's bytes, unpacked when they are compressed. Null when the record points outside the file.</summary>
	private static byte[] Open(byte[] file, int offset, int size)
	{
		if (offset <= 0 || size < 64 || offset >= file.Length - 64)
		{
			return null;
		}
		size = Math.Min(size, file.Length - offset);
		return (Binary.Name(file, offset, 4) == "YZLI") ? Inflate(file, offset, size) : Binary.Slice(file, offset, size);
	}

	/// <summary>Unpacks a YZLI block: "YZLI", the unpacked length (little-endian), eight more bytes, then zlib data.</summary>
	internal static byte[] Inflate(byte[] file, int offset, int size)
	{
		int length = BitConverter.ToInt32(file, offset + 4);
		Binary.Require(length > 0 && length < 64000000 && size > 18, "Unsupported compression.");
		byte[] content = new byte[length];
		using DeflateStream stream = new DeflateStream(new MemoryStream(file, offset + 18, size - 18), CompressionMode.Decompress);
		int total = 0;
		int read;
		while (total < length && (read = stream.Read(content, total, length - total)) > 0)
		{
			total += read;
		}
		return content;
	}

	private void ListTextures(byte[] pack)
	{
		for (int i = 16; i + 32 <= pack.Length && Binary.Name(pack, i + 16, 4) == "dds"; i += 32)
		{
			string name = Binary.Name(pack, i, 16);
			int size = (int)Binary.U32(pack, i + 20);
			int offset = (int)Binary.U32(pack, i + 24);
			textures[name] = () => Pixels.FromDds(Open(pack, offset, size) ?? new byte[0]);
		}
	}

	private Pixels Texture(Func<string, bool> wanted, Func<Pixels, bool> fits = null)
	{
		foreach (string name in textures.Keys.Where(wanted).ToArray())
		{
			if (!decoded.TryGetValue(name, out Pixels pixels))
			{
				try
				{
					pixels = textures[name]();
				}
				catch (Exception ex) when (ex is InvalidDataException || ex is IOException || ex is ArgumentException)
				{
					pixels = null;
				}
				decoded[name] = pixels;
			}
			if (pixels != null && (fits == null || fits(pixels)))
			{
				return pixels;
			}
		}
		return null;
	}

	/// <summary>The body skin. Some Reborn fighters keep it in a spare shorts slot, recognisable by its size.</summary>
	internal Pixels Skin
	{
		get
		{
			Func<Pixels, bool> body = (Pixels p) => p.Width == 2048 && p.Height == 2048;
			return Texture((string n) => n.EndsWith("_skin")) ?? Texture((string n) => n.EndsWith("_trunks_c_b"), body) ?? Texture((string n) => n.EndsWith("_trunks_c"), body);
		}
	}

	internal Pixels Eyes => Texture((string n) => n.EndsWith("_eye"));

	internal Pixels Hair => Texture((string n) => n.EndsWith("_hair_00"));

	private static float Float(byte[] b, int at)
	{
		return BitConverter.ToSingle(new byte[4] { b[at + 3], b[at + 2], b[at + 1], b[at] }, 0);
	}

	private static int Int(byte[] b, int at)
	{
		return (int)Binary.U32(b, at);
	}

	private static int Short(byte[] b, int at)
	{
		return (b[at] << 8) | b[at + 1];
	}

	private void ReadModel(byte[] b)
	{
		if (Binary.Name(b, 0, 4) != "JBOY")
		{
			return;
		}
		Skeleton skeleton = ReadSkeleton(b, Int(b, 32), Int(b, 40) + Base);
		int count = Int(b, 24);
		int found = 0;
		// Every part's record holds its material name ("yV..."); the fields around it have fixed places.
		for (int i = Int(b, 28) + Base; i + 64 < b.Length && found < count; i += 4)
		{
			if (b[i] == 'y' && b[i + 1] == 'V')
			{
				found++;
				Parts.Add(ReadPart(b, i, skeleton));
			}
		}
	}

	private static Skeleton ReadSkeleton(byte[] b, int count, int at)
	{
		Binary.Require(count > 0 && count < 1000 && at > 0 && at + 80L * count <= b.Length, "Unknown fighter skeleton.");
		Skeleton skeleton = new Skeleton();
		List<double[]> world = new List<double[]>();
		for (int i = 0; i < count; i++, at += 80)
		{
			skeleton.Names.Add(Binary.Name(b, at, 16));
			int parent = Int(b, at + 48);
			skeleton.Parents.Add(parent);
			double[] matrix = Matrix(Float(b, at + 16), Float(b, at + 20), Float(b, at + 24), Float(b, at + 32), Float(b, at + 36), Float(b, at + 40));
			if (parent >= 0 && parent < i)
			{
				matrix = Multiply(world[parent], matrix);
			}
			world.Add(matrix);
			skeleton.Joints.Add(new double[3] { matrix[3], matrix[7], matrix[11] });
		}
		return skeleton;
	}

	private static double[] Multiply(double[] a, double[] b)
	{
		double[] result = new double[16];
		for (int i = 0; i < 4; i++)
		{
			for (int j = 0; j < 4; j++)
			{
				for (int k = 0; k < 4; k++)
				{
					result[i * 4 + j] += a[i * 4 + k] * b[k * 4 + j];
				}
			}
		}
		return result;
	}

	/// <summary>Move to x, y, z after turning about X, then Y, then Z.</summary>
	private static double[] Matrix(double x, double y, double z, double turnX, double turnY, double turnZ)
	{
		double cx = Math.Cos(turnX), sx = Math.Sin(turnX), cy = Math.Cos(turnY), sy = Math.Sin(turnY), cz = Math.Cos(turnZ), sz = Math.Sin(turnZ);
		return new double[16]
		{
			cz * cy, cz * sy * sx - sz * cx, cz * sy * cx + sz * sx, x,
			sz * cy, sz * sy * sx + cz * cx, sz * sy * cx - cz * sx, y,
			-sy, cy * sx, cy * cx, z,
			0, 0, 0, 1
		};
	}

	private static Part ReadPart(byte[] b, int name, Skeleton skeleton)
	{
		Part part = new Part
		{
			Material = Binary.Name(b, name, 16),
			Count = Int(b, name + 36),
			Skeleton = skeleton
		};
		// The vertices follow one pointer per face shape (talking, blinking); the first set is the resting face.
		int shapes = Int(b, name - 24);
		int vertices = Int(b, name - 20) + Base + 4 * shapes;
		int weights = Int(b, name - 16) + Base;
		int coordinates = Int(b, name - 12) + Base;
		int strip = Int(b, name + 32) + Base;
		Binary.Require(part.Count > 0 && part.Count < 65536 && shapes >= 1 && shapes < 64 && vertices + 28L * part.Count <= b.Length && coordinates + 8L * part.Count <= b.Length && strip + 12 <= b.Length, "Unknown fighter mesh.");
		part.Vertices = new float[part.Count * 6];
		part.Coordinates = new float[part.Count * 2];
		for (int i = 0; i < part.Count; i++)
		{
			for (int k = 0; k < 6; k++)
			{
				part.Vertices[i * 6 + k] = Float(b, vertices + 28 * i + 4 * k);
			}
			part.Coordinates[i * 2] = Float(b, coordinates + 8 * i);
			part.Coordinates[i * 2 + 1] = Float(b, coordinates + 8 * i + 4);
		}
		ReadWeights(b, part, name, weights);
		int length = Int(b, strip + 4);
		int indices = Int(b, strip + 8) + Base;
		Binary.Require(length >= 0 && indices + 2L * length <= b.Length, "Unknown fighter mesh.");
		for (int i = 0; i + 2 < length; i++)
		{
			int x = Short(b, indices + 2 * i);
			int y = Short(b, indices + 2 * i + 2);
			int z = Short(b, indices + 2 * i + 4);
			if (x != y && y != z && x != z && x < part.Count && y < part.Count && z < part.Count)
			{
				part.Triangles.Add((i % 2 == 0) ? x : y);
				part.Triangles.Add((i % 2 == 0) ? y : x);
				part.Triangles.Add(z);
			}
		}
		return part;
	}

	/// <summary>Each vertex names entries of the part's own bone list, and that list counts the skeleton's bones from 1.</summary>
	private static void ReadWeights(byte[] b, Part part, int name, int at)
	{
		part.Bones = Enumerable.Repeat(-1, part.Count * BonesPerVertex).ToArray();
		part.Weights = new float[part.Count * BonesPerVertex];
		int record = name - 124;
		int perVertex = Int(b, name - 32);
		int listed = (record > 0) ? Int(b, record + 8) : 0;
		if (record <= 0 || Int(b, record) != part.Count || listed < 1 || listed > 20 || perVertex < 1 || perVertex > BonesPerVertex || at + 8L * perVertex * part.Count > b.Length)
		{
			return;
		}
		for (int i = 0; i < part.Count; i++)
		{
			for (int k = 0; k < perVertex; k++)
			{
				int from = at + (i * perVertex + k) * 8;
				if (b[from] < listed)
				{
					part.Bones[i * BonesPerVertex + k] = Int(b, record + 12 + 4 * b[from]) - 1;
					part.Weights[i * BonesPerVertex + k] = Float(b, from + 4);
				}
			}
		}
	}

	/// <summary>Models stand with their arms out. Turns everything below each shoulder down by the given angle.</summary>
	internal void LowerArms(double degrees)
	{
		foreach (Part part in Parts)
		{
			Skeleton skeleton = part.Skeleton;
			int left = skeleton.Names.IndexOf("Bip L UpperArm");
			int right = skeleton.Names.IndexOf("Bip R UpperArm");
			if (left < 0 || right < 0)
			{
				continue;
			}
			bool[] onLeft = Below(skeleton, left);
			bool[] onRight = Below(skeleton, right);
			for (int i = 0; i < part.Count; i++)
			{
				double leftShare = 0;
				double rightShare = 0;
				for (int k = 0; k < BonesPerVertex; k++)
				{
					int bone = part.Bones[i * BonesPerVertex + k];
					if (bone >= 0 && bone < onLeft.Length)
					{
						leftShare += onLeft[bone] ? part.Weights[i * BonesPerVertex + k] : 0;
						rightShare += onRight[bone] ? part.Weights[i * BonesPerVertex + k] : 0;
					}
				}
				double share = Math.Min(1, Math.Max(leftShare, rightShare));
				if (share > 0)
				{
					bool isLeft = leftShare >= rightShare;
					double turn = (isLeft ? 1 : -1) * degrees * share * Math.PI / 180;
					double[] joint = skeleton.Joints[isLeft ? left : right];
					Turn(part.Vertices, i * 6, turn, joint[0], joint[1]);
					Turn(part.Vertices, i * 6 + 3, turn, 0, 0);
				}
			}
		}
	}

	private static void Turn(float[] values, int at, double angle, double centreX, double centreY)
	{
		double x = values[at] - centreX;
		double y = values[at + 1] - centreY;
		values[at] = (float)(centreX + x * Math.Cos(angle) - y * Math.Sin(angle));
		values[at + 1] = (float)(centreY + x * Math.Sin(angle) + y * Math.Cos(angle));
	}

	private static bool[] Below(Skeleton skeleton, int top)
	{
		bool[] result = new bool[skeleton.Names.Count];
		for (int i = 0; i < result.Length; i++)
		{
			int bone = i;
			for (int step = 0; step < 100 && bone >= 0 && bone < result.Length; step++)
			{
				if (bone == top)
				{
					result[i] = true;
					break;
				}
				bone = skeleton.Parents[bone];
			}
		}
		return result;
	}

	/// <summary>Height of the top of the head (negative: Y points down).</summary>
	internal double HeadTop()
	{
		double top = 0;
		foreach (Part part in Parts.Where((Part p) => p.Material.Contains("Skin")))
		{
			for (int i = 0; i < part.Count; i++)
			{
				top = Math.Min(top, part.Vertices[i * 6 + 1]);
			}
		}
		return top;
	}

	/// <summary>
	/// Draws the upper body on a see-through background.
	/// </summary>
	/// <param name="size">Width and height of the picture.</param>
	/// <param name="yaw">Degrees the body is turned; 0 looks at the viewer.</param>
	/// <param name="top">Model height at the top edge.</param>
	/// <param name="span">Model units the picture covers.</param>
	internal Pixels Draw(int size, double yaw, double top, double span)
	{
		const int smooth = 2;
		int side = size * smooth;
		double[] depth = Enumerable.Repeat(double.MaxValue, side * side).ToArray();
		double[] colour = new double[side * side * 4];
		Pixels skin = Skin;
		Binary.Require(skin != null, "This fighter's skin can't be read.");
		// Hair has soft edges, so it goes over everything else.
		foreach (bool hair in new bool[2] { false, true })
		{
			foreach (Part part in Parts.Where((Part p) => p.Material.Contains("Hair") == hair))
			{
				bool hidden = part.Material.Contains("Mouthpiece") || part.Material.Contains("Glove") || part.Material.Contains("Trunks");
				Pixels texture = hidden ? null : (hair ? Hair : (part.Material.Contains("Eye") ? Eyes : skin));
				if (texture != null)
				{
					DrawPart(part, texture, hair, depth, colour, side, yaw, top, span);
				}
			}
		}
		Pixels result = new Pixels(size, size);
		for (int y = 0; y < size; y++)
		{
			for (int x = 0; x < size; x++)
			{
				double alpha = 0;
				double[] sum = new double[3];
				for (int i = 0; i < smooth * smooth; i++)
				{
					int from = ((y * smooth + i / smooth) * side + x * smooth + i % smooth) * 4;
					alpha += colour[from + 3];
					for (int k = 0; k < 3; k++)
					{
						sum[k] += colour[from + k] * colour[from + 3];
					}
				}
				if (alpha > 0)
				{
					int to = (y * size + x) * 4;
					for (int k = 0; k < 3; k++)
					{
						result.Data[to + k] = (byte)(sum[k] / alpha);
					}
					result.Data[to + 3] = (byte)(alpha / (smooth * smooth));
				}
			}
		}
		return result;
	}

	private static void DrawPart(Part part, Pixels texture, bool soft, double[] depth, double[] colour, int side, double yaw, double top, double span)
	{
		double cos = Math.Cos(yaw * Math.PI / 180);
		double sin = Math.Sin(yaw * Math.PI / 180);
		double scale = side / span;
		double[] place = new double[part.Count * 3];
		double[] light = new double[part.Count];
		double[] shine = new double[part.Count];
		for (int i = 0; i < part.Count; i++)
		{
			int at = i * 6;
			double x = part.Vertices[at] * cos + part.Vertices[at + 2] * sin;
			double z = -part.Vertices[at] * sin + part.Vertices[at + 2] * cos;
			double near = 1 / (1 + (z + 10) / 420.0);
			place[i * 3] = side / 2.0 + x * near * scale;
			place[i * 3 + 1] = ((part.Vertices[at + 1] - (top + span / 2)) * near + span / 2) * scale;
			place[i * 3 + 2] = z;
			// The stored normals point into the body.
			double nx = -(part.Vertices[at + 3] * cos + part.Vertices[at + 5] * sin);
			double ny = -part.Vertices[at + 4];
			double nz = part.Vertices[at + 3] * sin - part.Vertices[at + 5] * cos;
			double length = Math.Max(1E-06, Math.Sqrt(nx * nx + ny * ny + nz * nz));
			nx /= length;
			ny /= length;
			nz /= length;
			double key = Math.Max(0, -0.35 * nx - 0.55 * ny - 0.76 * nz);
			double fill = Math.Max(0, 0.75 * nx - 0.15 * ny - 0.64 * nz);
			double rim = Math.Max(0, 0.5 * nz + 0.55 * Math.Abs(nx));
			light[i] = 0.4 + 0.62 * key + 0.22 * fill + 0.05 * rim;
			shine[i] = soft ? 0 : (25.5 * Math.Pow(Math.Max(0, -0.2 * nx - 0.31 * ny - 0.93 * nz), 26));
		}
		double[] sample = new double[4];
		for (int t = 0; t < part.Triangles.Count; t += 3)
		{
			int a = part.Triangles[t];
			int b = part.Triangles[t + 1];
			int c = part.Triangles[t + 2];
			double ax = place[a * 3], ay = place[a * 3 + 1], bx = place[b * 3], by = place[b * 3 + 1], cx = place[c * 3], cy = place[c * 3 + 1];
			double area = (by - cy) * (ax - cx) + (cx - bx) * (ay - cy);
			if (!(Math.Abs(area) > 1E-09))
			{
				continue;
			}
			int left = (int)Math.Max(0, Math.Floor(Math.Min(ax, Math.Min(bx, cx))));
			int right = (int)Math.Min(side - 1, Math.Ceiling(Math.Max(ax, Math.Max(bx, cx))));
			int up = (int)Math.Max(0, Math.Floor(Math.Min(ay, Math.Min(by, cy))));
			int down = (int)Math.Min(side - 1, Math.Ceiling(Math.Max(ay, Math.Max(by, cy))));
			for (int y = up; y <= down; y++)
			{
				for (int x = left; x <= right; x++)
				{
					double wa = ((by - cy) * (x + 0.5 - cx) + (cx - bx) * (y + 0.5 - cy)) / area;
					double wb = ((cy - ay) * (x + 0.5 - cx) + (ax - cx) * (y + 0.5 - cy)) / area;
					double wc = 1 - wa - wb;
					if (wa < -1E-06 || wb < -1E-06 || wc < -1E-06)
					{
						continue;
					}
					double z = wa * place[a * 3 + 2] + wb * place[b * 3 + 2] + wc * place[c * 3 + 2];
					int at = y * side + x;
					if (z >= depth[at])
					{
						continue;
					}
					texture.Sample(wa * part.Coordinates[2 * a] + wb * part.Coordinates[2 * b] + wc * part.Coordinates[2 * c], wa * part.Coordinates[2 * a + 1] + wb * part.Coordinates[2 * b + 1] + wc * part.Coordinates[2 * c + 1], sample);
					double alpha = soft ? (sample[3] / 255) : 1;
					if (alpha < 0.06)
					{
						continue;
					}
					double bright = wa * light[a] + wb * light[b] + wc * light[c];
					double gloss = wa * shine[a] + wb * shine[b] + wc * shine[c];
					for (int k = 0; k < 3; k++)
					{
						colour[at * 4 + k] = colour[at * 4 + k] * (1 - alpha) + Math.Min(255, sample[k] * bright + gloss) * alpha;
					}
					colour[at * 4 + 3] = Math.Max(colour[at * 4 + 3], alpha * 255);
					if (alpha > 0.6)
					{
						depth[at] = z;
					}
				}
			}
		}
	}
}
