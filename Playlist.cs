using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaylistManager
{
	/// <summary>
	/// A collection of songs intended to be played in a specific order.
	/// </summary>
	/// <seealso cref="PlaylistManager.SongList" />
	internal class Playlist : SongList
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="Playlist"/> class.
		/// </summary>
		/// <param name="title">The title of the new list.</param>
		public Playlist(string title) : base(title) { }

		/// <summary>
		/// Shuffles this instance.
		/// </summary>
		public void Shuffle()
		{
			Random random = new Random();

			// Fisher-Yates shuffle algorithm
			for (int i = Songs.Count - 1; i > 0; i--)
			{
				int j = random.Next(i + 1);
				Song temp = Songs[i];
				Songs[i] = Songs[j];
				Songs[j] = temp;
			}
		}

		/// <summary>
		/// Displays all songs in the list, as well as the title and runtime.
		/// </summary>
		/// <returns>
		/// A <see cref="string" /> that represents this instance.
		/// </returns>
		public override string ToString()
		{
			string description = $"{Title} ({RuntimeInSeconds} seconds)\n";

			description += "-------------------------\n";

			for (int i = 0; i < Songs.Count; i++)
			{
				description += $"{i + 1}. {Songs[i].Title}\n";
			}

			return description;
		}
	}
}
