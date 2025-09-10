/**
*--------------------------------------------------------------------
* File name: SongList.cs
* Project name: Playlist Manager
* Solution name: Project 2 - Playlist Manager
*--------------------------------------------------------------------
* Author’s name and email: Alexandria Shattuck, shattuckam@etsu.edu
* Course-Section: CSCI 1260
* Creation Date: February 24, 2024
* Modified Date: March 5, 2024
* -------------------------------------------------------------------
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaylistManager
{
	/// <summary>
	/// A generic list of songs that can be adapted to a specific purpose.
	/// </summary>
	internal abstract class SongList
	{

		/// <summary>
		/// Gets the title of the song list.
		/// </summary>
		/// <value>
		/// The title.
		/// </value>
		public string Title { get; private set; }

		/// <summary>
		/// Gets or sets the songs.
		/// </summary>
		/// <value>
		/// A List<Song> containing all songs in the list.
		/// </value>
		public List<Song> Songs { get; protected set; }

		/// <summary>
		/// Gets the runtime of the song list.
		/// </summary>
		/// <value>
		/// How many seconds the list will take to play entirely.
		/// </value>
		public int RuntimeInSeconds { get; private set; }

		/// <summary>
		/// Initializes a new instance of the <see cref="SongList"/> class.
		/// </summary>
		/// <param name="title">The title of the new list.</param>
		public SongList(string title)
		{
			Title = title;
			Songs = new List<Song>();
			RuntimeInSeconds = 0;
		}

		/// <summary>
		/// Adds a new <see cref="Song"/> to the list.
		/// </summary>
		/// <param name="song">The song to add.</param>
		public void AddSong(Song song)
		{
			Songs.Add(song);
			RuntimeInSeconds += song.RuntimeInSeconds;
		}

		/// <summary>
		/// Find a song using the index.
		/// </summary>
		/// <param name="index">0-based location of the song in the list.</param>
		/// <returns>The <see cref="Song"/>.</returns>
		public Song GetSong(int index) => Songs[index];

		/// <summary>
		/// Find a song using the title.
		/// </summary>
		/// <param name="title">Title of the song to find.</param>
		/// <returns>The <see cref="Song"/>.</returns>
		public Song GetSong(string title) => Songs.Find(song => song.Title == title)!;

		/// <summary>
		/// Base case for Removing a song.
		/// </summary>
		/// <param name="song"><see cref="Song"/> to be removed</param>
		public void RemoveSong(Song song)
		{
			Songs.Remove(song);
			RuntimeInSeconds -= song.RuntimeInSeconds;
		}

		/// <summary>
		/// Remove a song using the index.
		/// </summary>
		/// <param name="index">0-based location of the song in the list.</param>
		public void RemoveSong(int index) => RemoveSong(GetSong(index));

		/// <summary>
		/// Remove a song using the title.
		/// </summary>
		/// <param name="title">Title of the song to remove.</param>
		public void RemoveSong(string title) => RemoveSong(GetSong(title));

	}
}
