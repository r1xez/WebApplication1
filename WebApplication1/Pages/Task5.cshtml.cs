using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApplication1.Pages
{
    public class Task5Model : PageModel
    {
        public class Quote
        {
            public string Text { get; set; }
            public string Author { get; set; }
            public string AuthorImageUrl { get; set; }

            public Quote(string text, string author, string authorImageUrl)
            {
                Text = text;
                Author = author;
                AuthorImageUrl = authorImageUrl;
            }
        }

        private static readonly List<Quote> Quotes = new()
        {
            new Quote(
                "C# is a modern, general-purpose programming language that is designed to be simple, powerful, and type-safe.",
                "Anders Hejlsberg",
                "data:image/jpeg;base64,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"
            ),
            new Quote(
                "C# has become one of the most productive programming languages for building a wide range of applications.",
                "Scott Hanselman",
                "https://pbs.twimg.com/profile_images/1854968611628367872/5YTRWqck_400x400.jpg"
            ),
            new Quote(
                "The great thing about C# is that it lets you focus on what you want to build rather than fighting the language.",
                "Jon Skeet",
                "https://itkonekt.com/media/2021/08/jonskeet_400x400_1.png"
            ),
            new Quote(
                "C# strikes a nice balance between performance, safety, and developer productivity.",
                "Herb Sutter",
                "https://squidex.jugru.team/api/assets/srm/2sR16ldIo95VnGluRtQYXp/herb-large-1.jpg?cache=3600&width=322&height=322&mode=CropUpsize"
            ),
            new Quote(
                "C# is a language designed to evolve, and that evolution is driven by real-world developer needs.",
                "Mads Torgersen",
                "https://cdn.sanity.io/images/fhoo4r9z/production/f392cae9f0b25240e2171ddbad664015f0d5905c-400x400.jpg?w=285&h=285&q=85&auto=format"
            )
        };

        public Quote? Selected { get; private set; }

        public void OnGet()
        {
            Selected = Quotes[Random.Shared.Next(Quotes.Count)];
        }
    }
}