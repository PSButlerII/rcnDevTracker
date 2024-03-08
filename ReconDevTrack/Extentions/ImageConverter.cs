using Svg;

namespace ReconDevTrack.Extentions
{
    public class ImageConverters
    {
        // This class is used to convert "*.svg" files to "*.png" files and "*.jpg" files

        public static void ConvertSvgToPng(string svgPath, string pngPath)
        {
            var svgDocument = SvgDocument.Open(svgPath);
            svgDocument.Draw().Save(pngPath);
        }

        public static void ConvertSvgToJpg(string svgPath, string jpgPath)
        {
            var svgDocument = SvgDocument.Open(svgPath);
            svgDocument.Draw().Save(jpgPath);
        }

        // go into the Images directory in the project and look for the svg files
        // then convert them to png and jpg files in the same directory in a new folder called "ConvertedImages"
        public static void ConvertAllSvgToPngAndJpg()
        {
            var svgFiles = Directory.GetFiles("Images", "*.svg");
            var pngPath = "ConvertedImagesjpg";
            var jpgPath = "ConvertedImagespng";
            Directory.CreateDirectory(pngPath);
            Directory.CreateDirectory(jpgPath);
            foreach (var svgFile in svgFiles)
            {
                var fileName = Path.GetFileNameWithoutExtension(svgFile);
                var pngFile = Path.Combine(pngPath, fileName + ".png");
                var jpgFile = Path.Combine(jpgPath, fileName + ".jpg");
                ConvertSvgToPng(svgFile, pngFile);
                ConvertSvgToJpg(svgFile, jpgFile);
            }
        }

    }
}
