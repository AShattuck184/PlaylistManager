/**
*--------------------------------------------------------------------
* File name: Song.cs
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
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaylistManager
{
	/// <summary>
	/// Metadata for a particular song.
	/// </summary>
	internal class Song
	{
		/// <summary>
		/// Gets the title.
		/// </summary>
		/// <value>
		/// The title.
		/// </value>
		public string Title { get; private set; }

		/// <summary>
		/// Gets the runtime in seconds.
		/// </summary>
		/// <value>
		/// The runtime in seconds.
		/// </value>
		public int RuntimeInSeconds { get; private set; }

		/// <summary>
		/// Gets the genres.
		/// </summary>
		/// <value>
		/// An array of <see cref="Genre"/>s.
		/// </value>
		public Genre[] Genres { get; private set; }


		/// <summary>
		/// A YouTube URL to the song.
		/// </summary>
		private string? youtubeUrl;

		/// <summary>
		/// Gets the youtube URL, controls the format of the URL to be set to https://.
		/// </summary>
		/// <value>
		/// The youtube URL.
		/// </value>
		public string? YoutubeUrl
		{
			get { return youtubeUrl; }
			private set
			{
				if (value != null && value.StartsWith("https://") == false)
				{
					//if the url doesn't start with https://, add it
					youtubeUrl = "https://" + value;
				}
				else
				{
					youtubeUrl = value;
				}
			}
		}

		/// <summary>
		/// Gets the album.
		/// </summary>
		/// <value>
		/// The album.
		/// </value>
		public Album? Album { get; private set; }

		/// <summary>
		/// Initializes a new instance of the <see cref="Song"/> class.
		/// </summary>
		/// <param name="title">The title.</param>
		/// <param name="runtimeInSeconds">The runtime in seconds.</param>
		/// <param name="genres">The genres.</param>
		/// <param name="youtubeUrl">The youtube URL.</param>
		/// <param name="album">The album.</param>
		public Song(string title, int runtimeInSeconds, Genre[] genres, string youtubeUrl, Album album)
		{
			Title = title;
			RuntimeInSeconds = runtimeInSeconds;
			Genres = genres;
			YoutubeUrl = youtubeUrl;
			Album = album;
		}

		/// <summary>
		/// Plays the song.
		/// </summary>
		public void Play()
		{
			if (YoutubeUrl != null)
			{
				//Open a browser window to the youtube url
				Process.Start(YoutubeUrl);
			}
		}

		/// <summary>
		/// Converts to string.
		/// </summary>
		/// <returns>
		/// A <see cref="string" /> containing the song's title, runtime, youtube url, and album info, if applicable.
		/// </returns>
		public override string ToString() => $"{Title} ({RuntimeInSeconds} seconds)"
											 //only add the youtube link at the end if it's not null
											 + YoutubeUrl != null ? $"- listen on YouTube at {YoutubeUrl}" : ""
											 + "\n"
											 //only add the album info at the end if it's not null
											 + Album != null ? $"Album: {Album.Title}\tArtist: {Album.Artist}\tReleased: {Album.ReleaseDate.Year}" : "";
	}
}
