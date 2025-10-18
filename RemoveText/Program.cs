using OpenCvSharp;
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Load image
        Mat image = Cv2.ImRead("input.png", ImreadModes.Color);

        // Assume you have a list of polygons
        // Each polygon: float array [x1,y1, x2,y2, x3,y3, x4,y4]
        List<float[]> polygons = new List<float[]>
        {
            new float[] { 100, 50, 200, 50, 200, 80, 100, 80 },
            new float[] { 300, 120, 380, 120, 380, 150, 300, 150 }
        };

        // Create mask same size as image
        Mat mask = new Mat(image.Rows, image.Cols, MatType.CV_8UC1, Scalar.Black);

        foreach (var poly in polygons)
        {
            // Convert float[] to Point[]
            Point[] pts = new Point[poly.Length / 2];
            for (int i = 0; i < poly.Length; i += 2)
            {
                pts[i / 2] = new Point((int)Math.Round(poly[i]), (int)Math.Round(poly[i + 1]));
            }

            // Fill polygon on mask
            Cv2.FillPoly(mask, new[] { pts }, Scalar.White);
        }

        // Inpaint
        Mat result = new Mat();
        Cv2.Inpaint(image, mask, result, 3, InpaintMethod.Telea);

        // Save result
        Cv2.ImWrite("output.png", result);

        Console.WriteLine("✅ Text removed and inpainted.");
    }
}
