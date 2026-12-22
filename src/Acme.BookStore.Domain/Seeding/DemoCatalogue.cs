using System;
using System.Collections.Generic;
using Acme.BookStore.Books;

namespace Acme.BookStore.Seeding;

/// <summary>Invented demo catalogue: fictional authors and titles, no real people (NFR-DATA).</summary>
public static class DemoCatalogue
{
    public sealed record DemoAuthor(string Name, DateTime BirthDate, string ShortBio);

    public sealed record DemoBook(string Author, string Name, BookType Type, DateTime PublishDate, float Price);

    public static readonly IReadOnlyList<DemoAuthor> Authors = new[]
    {
        new DemoAuthor("Mira Valdane", new DateTime(1961, 3, 14), "Writes sea-faring adventures set on invented archipelagos."),
        new DemoAuthor("Tobias Renquist", new DateTime(1948, 11, 2), "Former lighthouse keeper turned novelist of quiet, uneasy stories."),
        new DemoAuthor("Ilsa Ornwick", new DateTime(1975, 7, 21), "Science writer who explains the strange parts of everyday physics."),
        new DemoAuthor("Dario Quillfeather", new DateTime(1983, 1, 9), "Poet and translator of imaginary languages."),
        new DemoAuthor("Nadia Brightwell", new DateTime(1957, 5, 30), "Biographer of fictional inventors and forgotten explorers."),
        new DemoAuthor("Fenwick Osler", new DateTime(1969, 9, 17), "Dystopian storyteller fascinated by bureaucracies."),
        new DemoAuthor("Sunniva Haldor", new DateTime(1990, 12, 4), "Fantasy author building worlds out of weather."),
        new DemoAuthor("Kasimir Tolliver", new DateTime(1952, 2, 26), "Horror writer who prefers dread to gore."),
        new DemoAuthor("Odalys Marchetti", new DateTime(1978, 8, 8), "Hard science fiction with a soft spot for gardens."),
        new DemoAuthor("Rune Abernathy", new DateTime(1944, 4, 12), "Chronicler of small-town mysteries and long train journeys."),
        new DemoAuthor("Yelena Pruitt", new DateTime(1987, 10, 23), "Writes essays and verse about cities at night."),
        new DemoAuthor("Gideon Thackeray", new DateTime(1965, 6, 1), "Adventure novels for readers who like maps."),
    };

    public static readonly IReadOnlyList<DemoBook> Books = new[]
    {
        new DemoBook("Mira Valdane", "The Salt Meridian", BookType.Adventure, new DateTime(1994, 5, 3), 18.5f),
        new DemoBook("Mira Valdane", "Charts of the Drowned Isles", BookType.Adventure, new DateTime(1999, 9, 14), 21.0f),
        new DemoBook("Mira Valdane", "Lantern Season", BookType.Fantastic, new DateTime(2006, 3, 22), 16.75f),
        new DemoBook("Tobias Renquist", "The Keeper's Ledger", BookType.Horror, new DateTime(1982, 10, 31), 14.99f),
        new DemoBook("Tobias Renquist", "Fog Without End", BookType.Horror, new DateTime(1988, 11, 6), 15.5f),
        new DemoBook("Tobias Renquist", "A Quiet Tide", BookType.Biography, new DateTime(1997, 2, 17), 19.25f),
        new DemoBook("Ilsa Ornwick", "Why Spoons Ring", BookType.Science, new DateTime(2012, 4, 9), 24.0f),
        new DemoBook("Ilsa Ornwick", "The Tilt of Everything", BookType.Science, new DateTime(2016, 8, 30), 26.5f),
        new DemoBook("Ilsa Ornwick", "Small Physics for Large Mornings", BookType.Science, new DateTime(2021, 1, 12), 22.9f),
        new DemoBook("Dario Quillfeather", "Grammar of Rain", BookType.Poetry, new DateTime(2010, 6, 6), 12.0f),
        new DemoBook("Dario Quillfeather", "Seven Alphabets for Wind", BookType.Poetry, new DateTime(2015, 11, 19), 13.5f),
        new DemoBook("Dario Quillfeather", "Borrowed Syllables", BookType.Poetry, new DateTime(2020, 3, 3), 12.75f),
        new DemoBook("Nadia Brightwell", "The Cartographer of Clocks", BookType.Biography, new DateTime(1991, 7, 7), 20.0f),
        new DemoBook("Nadia Brightwell", "Odd Engines, Honest Men", BookType.Biography, new DateTime(2003, 9, 25), 23.4f),
        new DemoBook("Nadia Brightwell", "Letters from the Far Station", BookType.Adventure, new DateTime(2009, 12, 1), 17.8f),
        new DemoBook("Fenwick Osler", "Form 27-B", BookType.Dystopia, new DateTime(1996, 4, 4), 15.0f),
        new DemoBook("Fenwick Osler", "The Queue Republic", BookType.Dystopia, new DateTime(2002, 10, 10), 16.2f),
        new DemoBook("Fenwick Osler", "Stamped and Approved", BookType.Dystopia, new DateTime(2011, 5, 15), 17.45f),
        new DemoBook("Sunniva Haldor", "The Weather Throne", BookType.Fantastic, new DateTime(2014, 2, 2), 19.99f),
        new DemoBook("Sunniva Haldor", "Cloudwrights", BookType.Fantastic, new DateTime(2017, 7, 18), 20.5f),
        new DemoBook("Sunniva Haldor", "Storm Heir", BookType.Fantastic, new DateTime(2022, 9, 9), 21.75f),
        new DemoBook("Kasimir Tolliver", "The Third Stair", BookType.Horror, new DateTime(1985, 10, 13), 13.99f),
        new DemoBook("Kasimir Tolliver", "What the Cellar Remembers", BookType.Horror, new DateTime(1993, 10, 29), 14.5f),
        new DemoBook("Kasimir Tolliver", "Nine Doors, One Hallway", BookType.Horror, new DateTime(2001, 10, 5), 15.25f),
        new DemoBook("Odalys Marchetti", "Orbital Gardens", BookType.ScienceFiction, new DateTime(2008, 5, 20), 18.0f),
        new DemoBook("Odalys Marchetti", "The Slow Ship Hortensia", BookType.ScienceFiction, new DateTime(2013, 8, 12), 19.5f),
        new DemoBook("Odalys Marchetti", "Photosynthesis Protocol", BookType.ScienceFiction, new DateTime(2019, 1, 28), 20.25f),
        new DemoBook("Rune Abernathy", "The 4:15 to Nowhere in Particular", BookType.Adventure, new DateTime(1979, 3, 15), 12.5f),
        new DemoBook("Rune Abernathy", "The Postmaster's Alibi", BookType.Adventure, new DateTime(1986, 6, 20), 13.0f),
        new DemoBook("Yelena Pruitt", "Streetlight Ledger", BookType.Poetry, new DateTime(2018, 4, 14), 11.9f),
        new DemoBook("Yelena Pruitt", "Night Buses, Collected", BookType.Poetry, new DateTime(2023, 11, 11), 12.4f),
        new DemoBook("Gideon Thackeray", "North of the Last Map", BookType.Adventure, new DateTime(1998, 8, 8), 17.0f),
        new DemoBook("Gideon Thackeray", "The Compass Thieves", BookType.Adventure, new DateTime(2004, 2, 29), 17.9f),
        new DemoBook("Gideon Thackeray", "Rivers That Run Uphill", BookType.ScienceFiction, new DateTime(2010, 12, 12), 18.75f),
        new DemoBook("Gideon Thackeray", "An Atlas of Wrong Turns", BookType.Biography, new DateTime(2024, 5, 5), 25.0f),
    };
}
