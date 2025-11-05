using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace FileConvertor.Core.Converters
{
    public class HtmlToMarkdownConverter : BaseConverter
    {
        public override string SourceFormat => "html";
        public override string TargetFormat => "md";

        public override async Task ConvertAsync(Stream sourceStream, Stream targetStream)
        {
            await Task.Run(() =>
            {
                using var reader = new StreamReader(sourceStream, Encoding.UTF8);
                var html = reader.ReadToEnd();

                var markdown = ConvertHtmlToMarkdown(html);

                using var writer = new StreamWriter(targetStream, Encoding.UTF8);
                writer.Write(markdown);
                writer.Flush();
            });
        }

        private string ConvertHtmlToMarkdown(string html)
        {
            var markdown = html;

            // Convert headings
            markdown = Regex.Replace(markdown, @"<h1[^>]*>(.*?)</h1>", "# $1\n", RegexOptions.Singleline | RegexOptions.IgnoreCase);
            markdown = Regex.Replace(markdown, @"<h2[^>]*>(.*?)</h2>", "## $1\n", RegexOptions.Singleline | RegexOptions.IgnoreCase);
            markdown = Regex.Replace(markdown, @"<h3[^>]*>(.*?)</h3>", "### $1\n", RegexOptions.Singleline | RegexOptions.IgnoreCase);
            markdown = Regex.Replace(markdown, @"<h4[^>]*>(.*?)</h4>", "#### $1\n", RegexOptions.Singleline | RegexOptions.IgnoreCase);
            markdown = Regex.Replace(markdown, @"<h5[^>]*>(.*?)</h5>", "##### $1\n", RegexOptions.Singleline | RegexOptions.IgnoreCase);
            markdown = Regex.Replace(markdown, @"<h6[^>]*>(.*?)</h6>", "###### $1\n", RegexOptions.Singleline | RegexOptions.IgnoreCase);

            // Convert bold
            markdown = Regex.Replace(markdown, @"<strong[^>]*>(.*?)</strong>", "**$1**", RegexOptions.Singleline | RegexOptions.IgnoreCase);
            markdown = Regex.Replace(markdown, @"<b[^>]*>(.*?)</b>", "**$1**", RegexOptions.Singleline | RegexOptions.IgnoreCase);

            // Convert italic
            markdown = Regex.Replace(markdown, @"<em[^>]*>(.*?)</em>", "*$1*", RegexOptions.Singleline | RegexOptions.IgnoreCase);
            markdown = Regex.Replace(markdown, @"<i[^>]*>(.*?)</i>", "*$1*", RegexOptions.Singleline | RegexOptions.IgnoreCase);

            // Convert links
            markdown = Regex.Replace(markdown, @"<a[^>]*href=[""']([^""']*)[""'][^>]*>(.*?)</a>", "[$2]($1)", RegexOptions.Singleline | RegexOptions.IgnoreCase);

            // Convert images
            markdown = Regex.Replace(markdown, @"<img[^>]*src=[""']([^""']*)[""'][^>]*alt=[""']([^""']*)[""'][^>]*>", "![$2]($1)", RegexOptions.IgnoreCase);
            markdown = Regex.Replace(markdown, @"<img[^>]*src=[""']([^""']*)[""'][^>]*>", "![]($1)", RegexOptions.IgnoreCase);

            // Convert lists
            markdown = Regex.Replace(markdown, @"<ul[^>]*>", "", RegexOptions.IgnoreCase);
            markdown = Regex.Replace(markdown, @"</ul>", "\n", RegexOptions.IgnoreCase);
            markdown = Regex.Replace(markdown, @"<ol[^>]*>", "", RegexOptions.IgnoreCase);
            markdown = Regex.Replace(markdown, @"</ol>", "\n", RegexOptions.IgnoreCase);
            markdown = Regex.Replace(markdown, @"<li[^>]*>(.*?)</li>", "- $1\n", RegexOptions.Singleline | RegexOptions.IgnoreCase);

            // Convert paragraphs
            markdown = Regex.Replace(markdown, @"<p[^>]*>(.*?)</p>", "$1\n\n", RegexOptions.Singleline | RegexOptions.IgnoreCase);

            // Convert line breaks
            markdown = Regex.Replace(markdown, @"<br\s*/?>", "\n", RegexOptions.IgnoreCase);

            // Convert code
            markdown = Regex.Replace(markdown, @"<code[^>]*>(.*?)</code>", "`$1`", RegexOptions.Singleline | RegexOptions.IgnoreCase);
            markdown = Regex.Replace(markdown, @"<pre[^>]*>(.*?)</pre>", "```\n$1\n```\n", RegexOptions.Singleline | RegexOptions.IgnoreCase);

            // Remove remaining HTML tags
            markdown = Regex.Replace(markdown, @"<[^>]+>", "", RegexOptions.Singleline);

            // Decode HTML entities
            markdown = System.Net.WebUtility.HtmlDecode(markdown);

            // Clean up extra whitespace
            markdown = Regex.Replace(markdown, @"\n{3,}", "\n\n");

            return markdown.Trim();
        }
    }
}
