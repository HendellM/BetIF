using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace IFSP_BET.Data
{
    public static class ImagemUtil
    {

        public static byte[] ParaBytes(Image imagem, int ladoMax = 256)
        {
            double escala = Math.Min((double)ladoMax / imagem.Width,
                                     (double)ladoMax / imagem.Height);
            if (escala > 1) escala = 1;

            int largura = (int)(imagem.Width * escala);
            int altura = (int)(imagem.Height * escala);

            using (var reduzida = new Bitmap(imagem, largura, altura))
            using (var ms = new MemoryStream())
            {
                reduzida.Save(ms, ImageFormat.Png);
                return ms.ToArray();
            }
        }

        public static Image ParaImagem(byte[] bytes)
        {
            using (var ms = new MemoryStream(bytes))
            using (var original = Image.FromStream(ms))
                return new Bitmap(original); 
        }
    }
}