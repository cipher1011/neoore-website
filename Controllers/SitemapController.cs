using System.Text;
using Microsoft.AspNetCore.Mvc;

namespace NeooreWebsite.Controllers
{
    public class SitemapController : Controller
    {
        // GET: /sitemap.xml
        [HttpGet]
        [Route("sitemap.xml")]
        [Produces("application/xml")]
        public IActionResult Index()
        {
            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            var today = DateTime.UtcNow.ToString("yyyy-MM-dd");

            var pages = new[]
            {
                new { Url = "/",              Priority = "1.0", Freq = "weekly"  },
                new { Url = "/about",         Priority = "0.8", Freq = "monthly" },
                new { Url = "/training",      Priority = "0.9", Freq = "monthly" },
                new { Url = "/specialisation",Priority = "0.8", Freq = "monthly" },
                new { Url = "/contact",       Priority = "0.9", Freq = "monthly" },
                new { Url = "/privacy",       Priority = "0.3", Freq = "yearly"  }
            };

            var sb = new StringBuilder();
            sb.AppendLine("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
            sb.AppendLine("<urlset xmlns=\"http://www.sitemaps.org/schemas/sitemap/0.9\">");

            foreach (var page in pages)
            {
                sb.AppendLine("  <url>");
                sb.AppendLine($"    <loc>{baseUrl}{page.Url}</loc>");
                sb.AppendLine($"    <lastmod>{today}</lastmod>");
                sb.AppendLine($"    <changefreq>{page.Freq}</changefreq>");
                sb.AppendLine($"    <priority>{page.Priority}</priority>");
                sb.AppendLine("  </url>");
            }

            sb.AppendLine("</urlset>");

            return Content(sb.ToString(), "application/xml", Encoding.UTF8);
        }
    }
}