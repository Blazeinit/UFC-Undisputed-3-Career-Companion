using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace UFC3Editor;

public partial class EditorForm
{
	/// <summary>Writes a finished change to the open fighter, with a backup, and shows it.</summary>
	private void WriteFighter(Dictionary<string, byte[]> change, string action)
	{
		string backup = Transactions.Apply(root, fighter.Expected(), fighter.Output(change), checkGame: true, action, fighter.Name);
		fighter.Caf = File.ReadAllBytes(fighter.PathName);
		fighter.List = File.ReadAllBytes(fighter.ListPath);
		foreach (Fighter other in fighters.Items)
		{
			if (other.ListPath == fighter.ListPath)
			{
				other.List = fighter.List;
			}
		}
		LoadFighter();
		fighterDirty = false;
		status.Text = action + " saved. Backup: " + Path.GetFileName(backup) + ". Restart the game's career to see it.";
	}

	private bool Unsaved()
	{
		return fighterDirty && MessageBox.Show(this, "This fighter has unsaved changes, which will be lost. Continue?", "Unsaved changes", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes;
	}

	private void CopyStyle()
	{
		Binary.Require(fighter != null && fighter.Record == null && !fighter.Pending, "Select a created fighter.");
		Binary.Require(donors.SelectedItem is Donor, "Choose the roster fighter whose stance and movement you want.");
		Donor donor = (Donor)donors.SelectedItem;
		if (Unsaved())
		{
			return;
		}
		byte[] style = FighterStyle.Roster(root, donor.Id);
		Binary.Require(style != null, donor.Name + " has no stance and movement of his own.");
		if (MessageBox.Show(this, "Give " + fighter.Name + " the stance and movement of " + donor.Name + "?\n\nMoves, ratings and looks stay as they are. A backup is made first, and Default stance puts the created-fighter stance back.", "Copy stance and movement", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
		{
			WriteFighter(FighterStyle.Apply(fighter, style), "Stance from " + donor.Name);
		}
	}

	private void DefaultStyle()
	{
		Binary.Require(fighter != null && fighter.Record == null && !fighter.Pending, "Select a created fighter.");
		Binary.Require(!FighterStyle.IsDefault(fighter), fighter.Name + " already has the created-fighter stance and movement.");
		if (!Unsaved() && MessageBox.Show(this, "Put the created-fighter stance and movement back on " + fighter.Name + "?", "Default stance", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
		{
			WriteFighter(FighterStyle.Apply(fighter, FighterStyle.Default), "Default stance");
		}
	}

	private void ResetMoves()
	{
		Binary.Require(fighter != null && fighter.Career && fighter.Record == null && !fighter.Pending, "Select a created career fighter.");
		StartingMoves.Found found = StartingMoves.Find(root, fighter);
		Binary.Require(found != null, fighter.Name + "'s moves were never changed by the Companion on this PC, so these are the moves the game gave him.");
		if (!Unsaved() && MessageBox.Show(this, "Give " + fighter.Name + " back the " + found.Count + " moves he had before the Companion first changed them (" + found.Time.ToString("d MMM yyyy, HH:mm") + ")?\n\nMoves added since, in the game or here, are removed. Ratings and looks stay. A backup is made first.", "Reset moves", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
		{
			WriteFighter(StartingMoves.Apply(fighter, found.Save), "Moves reset");
		}
	}
}
