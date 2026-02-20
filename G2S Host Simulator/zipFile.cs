using System;
using System.IO;
using System.IO.Compression;
using System.Windows.Forms;

namespace G2S_Host_Simulator
{
    public class zipFile
    {
        /// <summary>
        /// Public Constructor
        /// </summary>
        public zipFile() { }

        /// <summary>
        /// Compress file
        /// </summary>
        /// <param name="pathAndFile"></param>
        public void Compress(string pathAndFile)
        {
            bool success = false;
            FileInfo fi = new FileInfo(pathAndFile);

            // Get the stream of the source file.
            using (FileStream inFile = fi.OpenRead())
            {
                // Prevent compressing hidden and already compressed files.
                if ((File.GetAttributes(fi.FullName) & FileAttributes.Hidden) != FileAttributes.Hidden & fi.Extension != ".gz")
                {
                    // Create the compressed file.
                    using (FileStream outFile = File.Create(fi.FullName + ".gz"))
                    {
                        using (GZipStream Compress = new GZipStream(outFile, CompressionMode.Compress))
                        {
                            // Copy the source file into the compression stream.
                            inFile.CopyTo(Compress);
                            success = true;
                            Compress.Close();
                            Compress.Dispose();
                        }
                        outFile.Close();
                        outFile.Dispose();
                    }
                }
                inFile.Close();
                inFile.Dispose();
            }
            if (success)
                fi.Delete();
        }


        /// <summary>
        /// Decompress file into same directory
        /// </summary>
        /// <param name="pathAndFile"></param>
        public string Decompress(string pathAndFile)
        {
            FileInfo fi = new FileInfo(pathAndFile);
            string newPathFile = Path.Combine(Application.StartupPath, "tmp", fi.Name.Remove(fi.Name.Length - fi.Extension.Length));

            // Get the stream of the source file.
            using (FileStream inFile = fi.OpenRead())
            {
                //Create the decompressed file.
                using (FileStream outFile = File.Create(newPathFile))
                {
                    using (GZipStream Decompress = new GZipStream(inFile, CompressionMode.Decompress))
                    {
                        // Copy the decompression stream into the output file.
                        Decompress.CopyTo(outFile);
                        Decompress.Close();
                        Decompress.Dispose();
                    }
                    outFile.Close();
                    outFile.Dispose();
                }
                inFile.Close();
                inFile.Dispose();
            }
            return newPathFile;
        }

    }
}
