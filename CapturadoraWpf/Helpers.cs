using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;


namespace CapturadoraWpf;

class Helpers
{
    private static byte[] BitmapToBytes(BitmapSource bitmap)
    {
        var encoder = new JpegBitmapEncoder
        {
            QualityLevel = 90
        };

        encoder.Frames.Add(BitmapFrame.Create(bitmap));

        using var ms = new MemoryStream();
        encoder.Save(ms);
        return ms.ToArray();
    }

}