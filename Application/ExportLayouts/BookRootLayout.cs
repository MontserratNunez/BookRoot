using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;

namespace Application.ExportLayouts
{
    /// <summary>
    /// Diseño de exportación con la identidad de BookRoot (docs/desing.md): pergamino, burdeos, óxido y ocre,
    /// Fraunces + Figtree. Es el diseño por defecto; los demás son temas opcionales.
    /// </summary>
    public static class BookRootLayout
    {
        public static string Generate(
            string username,
            IEnumerable<IGrouping<int, Domain.Entities.Interaction>> grouped,
            Dictionary<string, Domain.Entities.BookMetadata> bookDict,
            string filterLabel,
            int totalBooks)
        {
            var monthNames = System.Globalization.CultureInfo.GetCultureInfo("es-ES").DateTimeFormat.MonthNames;
            var body = new StringBuilder();

            foreach (var yearGroup in grouped)
            {
                body.Append($"<section class='year'><h2 class='year__title'>{yearGroup.Key}</h2>");

                var months = yearGroup.GroupBy(x => x.FinishedAt!.Value.Month).OrderByDescending(g => g.Key);
                foreach (var month in months)
                {
                    var books = month.Where(x => bookDict.ContainsKey(x.BookId)).OrderByDescending(x => x.FinishedAt).ToList();
                    if (books.Count == 0) continue;

                    body.Append($"<h3 class='month'>{WebUtility.HtmlEncode(monthNames[month.Key - 1])}<span class='month__count'>{books.Count}</span></h3><ul class='list'>");
                    foreach (var it in books)
                    {
                        var book = bookDict[it.BookId];
                        body.Append($@"<li class='book-row'>
                            <span class='day'>{it.FinishedAt:dd}</span>
                            <div class='info'><span class='title'>{WebUtility.HtmlEncode(book.Title)}</span><span class='author'>por {WebUtility.HtmlEncode(book.Author)}</span></div>
                            {Stars(it.Rating)}
                        </li>");
                    }
                    body.Append("</ul>");
                }
                body.Append("</section>");
            }

            if (totalBooks == 0)
                body.Append("<p class='empty'>No hay lecturas registradas en este período.</p>");

            return $@"<!DOCTYPE html>
<html lang=""es"">
<head>
<meta charset=""UTF-8"">
<meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
<title>Diario de lectura — {WebUtility.HtmlEncode(username)}</title>
<link rel=""preconnect"" href=""https://fonts.googleapis.com"">
<link rel=""preconnect"" href=""https://fonts.gstatic.com"" crossorigin>
<link href=""https://fonts.googleapis.com/css2?family=Fraunces:opsz,wght,SOFT@9..144,400..700,0..100&family=Figtree:wght@400;500;600;700&display=swap"" rel=""stylesheet"">
<style>{Css}{ExportPrint.Css}</style>
</head>
<body>
<main class=""wrap"">
<header class=""head"">
<span class=""brand"">BookRoot</span>
<span class=""eyebrow"">Diario de lectura</span>
<h1>@{WebUtility.HtmlEncode(username)}</h1>
<p class=""meta"">{WebUtility.HtmlEncode(filterLabel)} · {totalBooks} {(totalBooks == 1 ? "libro" : "libros")}</p>
</header>
{body}
<footer class=""foot"">Generado con BookRoot · {DateTime.Now:dd/MM/yyyy}</footer>
</main>
</body>
</html>";
        }

        private static string Stars(int? rating)
        {
            if (!rating.HasValue || rating.Value <= 0) return "<span class='stars none' aria-label='Sin calificación'></span>";
            var r = Math.Min(5, rating.Value);
            return $"<span class='stars' role='img' aria-label='{r} de 5 estrellas'>{new string('★', r)}<span class='off'>{new string('★', 5 - r)}</span></span>";
        }

        private const string Css = @"
:root{--ink:#2b1810;--ink-soft:#5b4030;--paper:#f7ecd9;--cream:#fcf5e7;--burgundy:#6e1f23;--rust:#b4471d;--ochre:#e0a43a;--line:rgba(43,24,16,.18)}
*{box-sizing:border-box}
body{margin:0;background:var(--paper);color:var(--ink);font-family:'Figtree',system-ui,sans-serif;line-height:1.6}
.wrap{max-width:820px;margin:0 auto;padding:clamp(1.4rem,5vw,3.5rem) 1.2rem 3rem}
.head{text-align:center;margin-bottom:2.6rem;display:grid;gap:.5rem;justify-items:center}
.brand{font-family:'Fraunces',Georgia,serif;font-weight:700;font-size:1.4rem;letter-spacing:-.02em}
.eyebrow{font-size:.78rem;font-weight:700;letter-spacing:.16em;text-transform:uppercase;color:var(--rust)}
h1{font-family:'Fraunces',Georgia,serif;font-weight:600;font-size:clamp(2.2rem,6vw,3.4rem);line-height:1.05;margin:0}
.meta{margin:0;color:var(--ink-soft)}
.year__title{font-family:'Fraunces',Georgia,serif;font-weight:600;font-size:clamp(2.2rem,6vw,3.2rem);color:var(--burgundy);margin:2.2rem 0 .4rem}
.month{display:flex;align-items:center;gap:.7rem;margin:1.5rem 0 .4rem;font-size:.82rem;font-weight:700;letter-spacing:.12em;text-transform:uppercase;color:var(--rust)}
.month::after{content:'';flex:1;height:1px;background:var(--line)}
.month__count{order:2;font-weight:600;color:var(--ink-soft)}
.list{list-style:none;margin:0;padding:0}
.book-row{display:grid;grid-template-columns:44px 1fr auto;gap:1rem;align-items:center;padding:.8rem .2rem}
.book-row+.book-row{border-top:1px solid var(--line)}
.day{display:grid;place-items:center;width:38px;height:38px;border-radius:50%;background:var(--ochre);color:#3d1216;font-family:'Fraunces',Georgia,serif;font-weight:700}
.title{display:block;font-family:'Fraunces',Georgia,serif;font-weight:600;font-size:1.15rem;line-height:1.2}
.author{display:block;color:var(--ink-soft);font-size:.9rem}
.stars{color:var(--rust);letter-spacing:.1em;white-space:nowrap}
.stars .off{color:rgba(43,24,16,.28)}
.stars.none{display:none}
.empty{text-align:center;color:var(--ink-soft);padding:3rem 0}
.foot{margin-top:3rem;padding-top:1.2rem;border-top:1px solid var(--line);text-align:center;font-size:.85rem;color:var(--ink-soft)}
@media(max-width:520px){.book-row{grid-template-columns:38px 1fr}.stars{grid-column:2}}
";
    }
}
