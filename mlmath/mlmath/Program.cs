using System;

namespace MLImageMathProcess
{
    class Program
    {
        static void Main(string[] args)
        {
            double[,] inputImage = {
                { 0, 10, 10, 10, 0 },
                { 0, 10, 10, 10, 0 },
                { 0, 10, 10, 10, 0 },
                { 0, 10, 10, 10, 0 },
                { 0, 10, 10, 10, 0 }
            };

            double[,] kernel = {
                { 1, 0, -1 },
                { 1, 0, -1 },
                { 1, 0, -1 }
            };

            Console.WriteLine("--- Orijinal Goruntu Matrisi ---");
            PrintMatrix(inputImage);

            Console.WriteLine("\n--- Islem Basliyor (Convolution) ---");

            double[,] featureMap = ApplyConvolution(inputImage, kernel);

            Console.WriteLine("\n--- Sonuc (Feature Map) ---");
            PrintMatrix(featureMap);

            Console.WriteLine("\nSonuc: -10 ve 10 degerleri kenarlari temsil eder.");
            Console.WriteLine("Cikmak icin Enter'a basin...");
            Console.ReadLine();
        }

        static double[,] ApplyConvolution(double[,] image, double[,] filter)
        {
            int imageRows = image.GetLength(0);
            int imageCols = image.GetLength(1);
            int kernelRows = filter.GetLength(0);
            int kernelCols = filter.GetLength(1);

            int outputRows = imageRows - kernelRows + 1;
            int outputCols = imageCols - kernelCols + 1;

            double[,] output = new double[outputRows, outputCols];

            for (int i = 0; i < outputRows; i++)
            {
                for (int j = 0; j < outputCols; j++)
                {
                    double sum = 0;
                    for (int ki = 0; ki < kernelRows; ki++)
                    {
                        for (int kj = 0; kj < kernelCols; kj++)
                        {
                            sum += image[i + ki, j + kj] * filter[ki, kj];
                        }
                    }
                    output[i, j] = sum;
                }
            }
            return output;
        }

        static void PrintMatrix(double[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Console.Write(string.Format("{0,5}", matrix[i, j]) + " ");
                }
                Console.WriteLine();
            }
        }
    }
}