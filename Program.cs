/**
*--------------------------------------------------------------------
* File name: Program.cs
* Project name: Playlist Manager
* Solution name: Project 2 - Playlist Manager
*--------------------------------------------------------------------
* Author’s name and email: Alexandria Shattuck, shattuckam@etsu.edu
* Course-Section: CSCI 1260
* Creation Date: February 24, 2024
* Modified Date: March 5, 2024
* -------------------------------------------------------------------
*/
using PlaylistManager;

namespace PlaylistManager
{
	internal class Program
	{
		static void Main(string[] args)
		{
			Playlist playlist = null;

			List<Album> albums = new List<Album>();

			while (true)
			{
				Console.WriteLine("Menu:");
				Console.WriteLine("1. Create an Album");
				Console.WriteLine("2. Create a new playlist (or overwrite the current one, if one exists).");
				Console.WriteLine("3. Add a Song to the playlist");
				Console.WriteLine("4. Remove a Song from the playlist");
				Console.WriteLine("5. Shuffle Playlist");
				Console.WriteLine("6. Play a Song");
				Console.WriteLine("7. Display the playlist");
				Console.WriteLine("8. Exit");
				Console.WriteLine();

				Console.Write("Enter your choice (1-8): ");
				string choice = Console.ReadLine();
				Console.WriteLine();

				switch (choice)
				{
					case "1":
						albums.Add(CreateAlbum());
						break;
					case "2":
						playlist = CreatePlaylist();
						break;
					case "3":
						AddSong(playlist, albums);
						break;
					case "4":
						RemoveSong(playlist);
						break;
					case "5":
						ShufflePlaylist(playlist);
						break;
					case "6":
						PlaySong(playlist);
						break;
					case "7":
						DisplaySongList(playlist);
						break;
					case "8":
						Console.WriteLine("Goodbye!");
						return;
					default:
						Console.WriteLine("Invalid choice. Please try again.");
						break;
				}

				Console.WriteLine();
			}
		}

		/// <summary>
		/// Creates a new album based on user input.
		/// </summary>
		/// <returns>The created album.</returns>
		static Album CreateAlbum()
		{
			Console.Write("Enter the album title: ");
			string title = Console.ReadLine();

			Console.Write("Enter the artist name: ");
			string artist = Console.ReadLine();

			Console.Write("Enter the release date (YYYY-MM-DD): ");
			DateTime releaseDate = DateTime.Parse(Console.ReadLine());

			Album album = new Album(title, artist, releaseDate);
			Console.WriteLine($"Album '{album}' created successfully! Continue by adding songs...");

			do
			{
				AddSong(album);
				Console.WriteLine("Type \"done\" if that was the last song.");
			} while (Console.ReadLine().ToLower() != "done");

			return album;
		}

		/// <summary>
		/// Creates a new playlist based on user input.
		/// </summary>
		/// <returns>The created playlist.</returns>
		static Playlist CreatePlaylist()
		{
			Console.Write("Enter the playlist title: ");
			string title = Console.ReadLine();

			Playlist playlist = new Playlist(title);
			Console.WriteLine($"Playlist created successfully!");

			return playlist;
		}

		/// <summary>
		/// Adds a song to the specified song list. The added song will not be associated with an album.
		/// </summary>
		/// <param name="songList">The song list to add the song to.</param>
		static void AddSong(SongList songList)
		{
			if (songList == null)
			{
				Console.WriteLine("Please create an album or playlist first.");
				return;
			}

			Console.Write("Enter the song title: ");
			string title = Console.ReadLine();

			Console.Write("Enter the song runtime in seconds: ");
			int runtimeInSeconds = int.Parse(Console.ReadLine());

			Console.Write("Enter the song genres (comma-separated): ");
			string[] genreNames = Console.ReadLine().Split(',');

			// Convert the genre strings to Genre enum values
			Genre[] genres = new Genre[genreNames.Length];
			for (int i = 0; i < genreNames.Length; i++)
			{
				genres[i] = (Genre)Enum.Parse(typeof(Genre), genreNames[i].Trim(), true);
			}

			Console.Write("Enter the YouTube URL (optional): ");
			string youtubeUrl = Console.ReadLine();

			Song song = new Song(title, runtimeInSeconds, genres, youtubeUrl, null);
			songList.AddSong(song);
			Console.WriteLine($"Song '{song.Title}' added successfully!");
		}

		/// <summary>
		/// Adds a song to the specified playlist from the available albums.
		/// </summary>
		/// <param name="songList">The playlist to add the song to.</param>
		/// <param name="albums">The list of available albums.</param>
		static void AddSong(SongList songList, List<Album> albums)
		{
			if (songList == null)
			{
				Console.WriteLine("Please create an album or playlist first.");
				return;
			}

			// If there are no albums, don't allow the user to choose from an album
			if (albums.Count == 0)
			{
				AddSong(songList);
				return;
			}

			Console.WriteLine("Is the song in an album?");

			if (Console.ReadLine().ToLower() == "yes")
			{
				Console.WriteLine("Select an Album:");
				Console.WriteLine("------------------------");

				// Iterate through the albums and display them with their indices
				for (int i = 0; i < albums.Count; i++)
				{
					Console.WriteLine($"{i + 1}. {albums[i]}");
				}

				// Prompt the user to enter their choice and store it as 'index'
				Console.Write($"Enter your choice (1-{albums.Count}): ");
				int index = int.Parse(Console.ReadLine()) - 1;

				// Retrieve the selected album based on the index
				Album album = albums[index];

				// Display prompt for selecting a song from the album
				Console.WriteLine("Select a song to add: ");
				Console.WriteLine("------------------------");

				// Iterate through the songs in the album and display them with their indices
				for (int i = 0; i < album.Songs.Count; i++)
				{
					Console.WriteLine($"{i + 1}. {album.Songs[i].Title}");
				}

				// Prompt the user to enter their choice and update the 'index' variable
				Console.Write($"Enter your choice (1-{album.Songs.Count}): ");
				index = int.Parse(Console.ReadLine()) - 1;

				// Add the selected song to the songList
				songList.AddSong(album.Songs[index]);

				Console.WriteLine($"Song '{album.Songs[index].Title}' added successfully!");
			}

			else AddSong(songList);
			return;
		}

		/// <summary>
		/// Removes a song from the specified song list.
		/// </summary>
		/// <param name="songList">The song list to remove the song from.</param>
		static void RemoveSong(SongList songList)
		{
			if (songList == null)
			{
				Console.WriteLine("Please create an album or playlist first.");
				return;
			}

			Console.Write("Enter the song title to remove: ");
			string title = Console.ReadLine();

			try
			{
				songList.RemoveSong(title);
				Console.WriteLine($"Song '{title}' removed successfully!");
			}
			catch (Exception e)
			{
				Console.WriteLine($"Error: {e.Message}");
			}
		}

		/// <summary>
		/// Shuffles the songs in the specified playlist.
		/// </summary>
		/// <param name="songList">The playlist to shuffle.</param>
		static void ShufflePlaylist(SongList songList)
		{
			if (songList == null || !(songList is Playlist))
			{
				Console.WriteLine("Please create a playlist first.");
				return;
			}

			Playlist playlist = (Playlist)songList;
			playlist.Shuffle();
			Console.WriteLine("Playlist shuffled successfully!");
		}

		/// <summary>
		/// Plays the specified song from the song list.
		/// </summary>
		/// <param name="songList">The song list containing the song.</param>
		static void PlaySong(SongList songList)
		{
			if (songList == null)
			{
				Console.WriteLine("Please create an album or playlist first.");
				return;
			}

			Console.Write("Enter the track number to play: ");
			int index = int.Parse(Console.ReadLine()) - 1;

			Song song = songList.GetSong(index);

			Console.WriteLine(song);

			try
			{
				song.Play();
			}
			catch (Exception e)
			{
				Console.WriteLine($"Error Playing Song: {e.Message}");
			}
		}

		/// <summary>
		/// Displays the contents of the specified song list.
		/// </summary>
		/// <param name="songList">The song list to display.</param>
		static void DisplaySongList(SongList songList)
		{
			if (songList == null)
			{
				Console.WriteLine("Please create an album or playlist first.");
				return;
			}

			Console.WriteLine(songList);
		}
	}
}