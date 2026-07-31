using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using System;
using System.Drawing;
using System.IO;
using ImageMagick;
//using static System.Net.Mime.MediaTypeNames;


class Program
{
    //COLORES 
    static readonly MCvScalar ColorBlanco = new MCvScalar(255, 255, 255);
    static readonly MCvScalar ColorPersonalizado = new MCvScalar(161, 255, 254); // BGR
    //static readonly MCvScalar ColorBlancoRaro = new MCvScalar(250, 250, 250);


    static void Main(string[] args)
    {
        string carpetaOrigen = @"C:\Users\Javier\Desktop\TEST\ORIGEN";
        string carpetaDestino = @"C:\Users\Javier\Desktop\TEST\LIMPIAS";

        Directory.CreateDirectory(carpetaDestino);

        // 🔧 Márgenes generales VERDES
        //

        //int margenIzquierdo = 190; //ANILLADO IZQUIERDO
        int margenIzquierdo = 20;
        int margenDerecho = 17;
        //int margenDerecho = 170; //ANILLADO DERECHO
        int margenSuperior = 17;
        //int margenSuperior = 125; //ANILLADO SUP
        int margenInferior = 20;
        //int margenInferior = 92; //ANILLADO INF

        // 🔧 Margen extra izquierdo (posición y tamaño) AZUL
        int margenIzqExtraX = -30;
        //int margenIzqExtraX = 2350; //otro extremo
        int margenIzqExtraY = 1000;
        int margenIzqExtraW = 200;
        int margenIzqExtraH = 1320;

        //🔧 Margen extra izquierdo (posición y tamaño) MORADO
        /*
        int margenMoradoExtraX = 0;
        int margenMoradoExtraY = 0;
        int margenMoradoExtraW = 420; //horizontal
        int margenMoradoExtraH = 320; //alto
        */

        //MORADO PARTE SUPERIOR PERFORACIONES
        int margenMoradoExtraX = 1000;
        int margenMoradoExtraY = 0;
        int margenMoradoExtraW = 1500; //horizontal
        int margenMoradoExtraH = 176; //alto



        foreach (var archivo in Directory.GetFiles(carpetaOrigen, "*.png"))
        {
            string nombreArchivo = Path.GetFileName(archivo);
            string salida = Path.Combine(carpetaDestino, nombreArchivo);

            LimpiarBordes(archivo, salida,
                margenIzquierdo, margenDerecho, margenSuperior, margenInferior,
                margenIzqExtraX, margenIzqExtraY, margenIzqExtraW, margenIzqExtraH,
                margenMoradoExtraX, margenMoradoExtraY, margenMoradoExtraW, margenMoradoExtraH
                );
        }

        System.Diagnostics.Process.Start("explorer", carpetaDestino);
        Console.WriteLine("¡Limpieza completa!");
    }

    static void LimpiarBordes(string pathEntrada, string pathSalida,
        int margenIzq, int margenDer, int margenSup, int margenInf,
        int margenIzqExtraX, int margenIzqExtraY, int margenIzqExtraW, int margenIzqExtraH,
        int margenMoradoExtraX, int margenMoradoExtraY, int margenMoradoExtraW, int margenMoradoExtraH)
    {
        var img = CvInvoke.Imread(pathEntrada, ImreadModes.Color);
        var imgMargen = img.Clone();

        // 💚 Márgenes verdes (estándar)
        AplicarMargenesVerdes(img, imgMargen, margenIzq, margenDer, margenSup, margenInf);

        // 💙 Margen azul (extra)
        //AplicarMargenAzul(img, imgMargen, margenIzqExtraX, margenIzqExtraY, margenIzqExtraW, margenIzqExtraH);

        // 💙 Margen Morado (extra)
        //AplicarMargenMorado(img, imgMargen, margenMoradoExtraX, margenMoradoExtraY, margenMoradoExtraW, margenMoradoExtraH);

        // 👁 Vista previa (comentable sin afectar la lógica)
        MostrarVistaPrevia(imgMargen, escala: 0.25);

        // Guardar imagen limpia
        GuardarConDPI(img, pathSalida, pathEntrada);

    }

    static void AplicarMargenesVerdes(Mat imgDestino, Mat imgParaPrevisualizar,
        int izq, int der, int sup, int inf)
    {
        Rectangle[] margenes = new Rectangle[]
        {
            new Rectangle(0, 0, izq, imgDestino.Rows),                            // Izquierdo
            new Rectangle(imgDestino.Cols - der, 0, der, imgDestino.Rows),       // Derecho
            new Rectangle(0, 0, imgDestino.Cols, sup),                            // Superior
            new Rectangle(0, imgDestino.Rows - inf, imgDestino.Cols, inf)        // Inferior
        };

        DibujarRectangulos(imgParaPrevisualizar, margenes, new MCvScalar(0, 255, 0)); // Verde
        PintarRectangulos(imgDestino, margenes, ColorBlanco);        // Blanco
    }

    static void AplicarMargenAzul(Mat imgDestino, Mat imgParaPrevisualizar,
        int x, int y, int w, int h)
    {
        Rectangle margenAzul = new Rectangle(x, y, w, h);
        DibujarRectangulos(imgParaPrevisualizar, new[] { margenAzul }, new MCvScalar(255, 0, 0)); // Azul
        PintarRectangulos(imgDestino, new[] { margenAzul }, ColorBlanco);         // Blanco
    }

    static void AplicarMargenMorado(Mat imgDestino, Mat imgParaPrevisualizar,
        int x, int y, int w, int h)
    {
        Rectangle margenMorado = new Rectangle(x, y, w, h);
        DibujarRectangulos(imgParaPrevisualizar, new[] { margenMorado }, new MCvScalar(255, 0, 255)); // Morado
        PintarRectangulos(imgDestino, new[] { margenMorado }, ColorBlanco);         // Blanco
    }

    static void DibujarRectangulos(Mat imagen, Rectangle[] rects, MCvScalar color)
    {
        foreach (var rect in rects)
        {
            CvInvoke.Rectangle(imagen, rect, color, 2);
        }
    }

    static void PintarRectangulos(Mat imagen, Rectangle[] rects, MCvScalar color)
    {
        foreach (var rect in rects)
        {
            CvInvoke.Rectangle(imagen, rect, color, -1); // -1 = rellenar
        }
    }

    static void MostrarVistaPrevia(Mat imagen, double escala)
    {
        Size tamañoEscalado = new Size((int)(imagen.Width * escala), (int)(imagen.Height * escala));
        var imgPreview = new UMat();
        CvInvoke.Resize(imagen, imgPreview, tamañoEscalado);
        CvInvoke.Imshow("Vista previa de márgenes", imgPreview);
        CvInvoke.WaitKey(0);
    }

    static void GuardarConDPI(Mat imagen, string pathSalida, string pathEntradaOriginal)
    {
        // Leer DPI original
        using (var original = Image.FromFile(pathEntradaOriginal))
        {
            float dpiX = original.HorizontalResolution;
            float dpiY = original.VerticalResolution;

            // Convertir Mat (de EmguCV) a Bitmap
            using (var bitmap = imagen.ToBitmap())
            {
                // Guardar temporalmente a un MemoryStream para pasar a MagickImage
                using (var ms = new MemoryStream())
                {
                    bitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                    ms.Position = 0;

                    using (var magickImage = new MagickImage(ms))
                    {
                        // Establecer la resolución (DPI) exacta
                        magickImage.Density = new Density(dpiX, dpiY, DensityUnit.PixelsPerInch);
                        magickImage.Write(pathSalida);
                    }
                }
            }
        }
    }

}