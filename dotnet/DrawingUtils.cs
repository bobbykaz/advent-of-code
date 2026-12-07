namespace aoc;
using SkiaSharp;

public class DrawingUtils {
    public static void SkiaBitmapExample() {
        var bitmap = new SKBitmap(100, 100);
        using var canvas = new SKCanvas(bitmap);
        
        canvas.Clear(SKColors.Gray);
        bitmap.SetPixel(10, 10, SKColors.Red);    
        
        using var stream = File.OpenWrite("output.png");
        bitmap.Encode(stream, SKEncodedImageFormat.Png, 100);
    }
}