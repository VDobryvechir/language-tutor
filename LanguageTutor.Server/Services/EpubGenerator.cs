using System;
using System.IO;
using System.IO.Compression;
using System.Text;

namespace LanguageTutor.Server.Services
{
    public class EpubGenerator
    {
        public static void GenerateEpub(List<string> xhtmls, string epubFile, string title, string author)
        {
            if (xhtmls.Count==0)
                throw new FileNotFoundException("XHTML data not found.");

            if (File.Exists(epubFile))
                File.Delete(epubFile);

            using (FileStream epubStream = new FileStream(epubFile, FileMode.Create))
            using (ZipArchive zip = new ZipArchive(epubStream, ZipArchiveMode.Create))
            {
                // 1. mimetype (must be first & uncompressed)
                ZipArchiveEntry mimeEntry = zip.CreateEntry("mimetype", CompressionLevel.NoCompression);
                using (var writer = new StreamWriter(mimeEntry.Open()))
                    writer.Write("application/epub+zip");

                // 2. META-INF/container.xml
                AddText(zip, "META-INF/container.xml", ContainerXml());

                // 3. XHTML content
                for (int i = 0; i < xhtmls.Count; i++)
                {
                    var name = $"OEBPS/chapter{i + 1}.xhtml";
                    AddText(zip, name, xhtmls[i]);
                }

                // 4. OPF package file
                AddText(zip, "OEBPS/content.opf", ContentOpf(title, author, xhtmls.Count));

                // 5. TOC (NCX)
                AddText(zip, "OEBPS/toc.ncx", TocNcx(title, xhtmls.Count));
            }
        }

        static void AddText(ZipArchive zip, string path, string content)
        {
            ZipArchiveEntry entry = zip.CreateEntry(path, CompressionLevel.Optimal);
            using (var writer = new StreamWriter(entry.Open(), Encoding.UTF8))
                writer.Write(content);
        }

        static string ContainerXml() => @"<?xml version=""1.0""?>
<container version=""1.0"" xmlns=""urn:oasis:names:tc:opendocument:xmlns:container"">
  <rootfiles>
    <rootfile full-path=""OEBPS/content.opf"" media-type=""application/oebps-package+xml""/>
  </rootfiles>
</container>";

        static string ContentOpf(string title, string author, int chapterCount)
        {
            var manifest = new StringBuilder();
            var spine = new StringBuilder();

            manifest.AppendLine(@"<item id=""ncx"" href=""toc.ncx"" media-type=""application/x-dtbncx+xml""/>");

            for (int i = 1; i <= chapterCount; i++)
            {
                manifest.AppendLine($@"<item id=""c{i}"" href=""chapter{i}.xhtml"" media-type=""application/xhtml+xml""/>");
                spine.AppendLine($@"<itemref idref=""c{i}""/>");
            }

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<package version=""2.0"" xmlns=""http://www.idpf.org/2007/opf"" unique-identifier=""BookId"">
  <metadata xmlns:dc=""http://purl.org/dc/elements/1.1/"">
    <dc:title>{title}</dc:title>
    <dc:creator>{author}</dc:creator>
    <dc:language>en</dc:language>
    <dc:identifier id=""BookId"">urn:uuid:{System.Guid.NewGuid()}</dc:identifier>
  </metadata>
  <manifest>
    {manifest}
  </manifest>
  <spine toc=""ncx"">
    {spine}
  </spine>
</package>";
        }

        static string TocNcx(string title, int chapterCount)
        {
            var navPoints = new StringBuilder();

            for (int i = 1; i <= chapterCount; i++)
            {
                navPoints.AppendLine($@"
    <navPoint id=""nav{i}"" playOrder=""{i}"">
      <navLabel><text>V {i}</text></navLabel>
      <content src=""chapter{i}.xhtml""/>
    </navPoint>");
            }

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<!DOCTYPE ncx PUBLIC ""-//NISO//DTD ncx 2005-1//EN""
 ""http://www.daisy.org/z3986/2005/ncx-2005-1.dtd"">
<ncx xmlns=""http://www.daisy.org/z3986/2005/ncx/"" version=""2005-1"">
  <head>
    <meta name=""dtb:uid"" content=""urn:uuid:{System.Guid.NewGuid()}""/>
  </head>
  <docTitle><text>{title}</text></docTitle>
  <navMap>
    {navPoints}
  </navMap>
</ncx>";
        }

    }
}


