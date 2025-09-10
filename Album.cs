/**
*--------------------------------------------------------------------
* File name: Album.cs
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
	/// A collection of songs with metadata.
	/// </summary>
	/// <seealso cref="PlaylistManager.SongList" />
	internal class Album : SongList
	{
		/// <summary>
		/// Gets the artist name.
		/// </summary>
		/// <value>
		/// The name of the artist/band who wrote the album.
		/// </value>
		public string Artist { get; private set; }

		/// <summary>
		/// Gets the band members.
		/// </summary>
		/// <value>
		/// The name of each band member.
		/// </value>
		public string[] BandMembers { get; private set; }

		/// <summary>
		/// Gets the release date.
		/// </summary>
		/// <value>
		/// The release date.
		/// </value>
		public DateTime ReleaseDate { get; private set; }

		/// <summary>
		/// Initializes a new instance of the <see cref="Album"/> class.
		/// </summary>
		/// <param name="title">The title.</param>
		/// <param name="artist">The artist.</param>
		/// <param name="releaseDate">The release date.</param>
		public Album(string title, string artist, DateTime releaseDate) : base(title)
		{
			Artist = artist;
			BandMembers = new string[] { artist };
			ReleaseDate = releaseDate;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="Album"/> class with a list of band members.
		/// </summary>
		/// <param name="title">The title.</param>
		/// <param name="artist">The artist.</param>
		/// <param name="releaseDate">The release date.</param>
		/// <param name="bandMembers">The band members.</param>
		public Album(string title, string artist, DateTime releaseDate, string[] bandMembers) : base(title)
		{
			Artist = artist;
			BandMembers = bandMembers;
			ReleaseDate = releaseDate;
		}

		/// <summary>
		/// Returns information about the album as a <see cref="string" />.
		/// </summary>
		/// <returns>
		/// A <see cref="string" /> that represents the album.
		/// </returns>
		public override string ToString() => $"{Title} by {Artist} ({ReleaseDate.Year})";
	}
}