using Tesseract;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.Drawing.Processing;
using SixLabors.Fonts;

public class ImageTextMarker
{
    public void MarkTextInImage(string imagePath, string outputPath, string textToFind, string watermarkText = "")
    {
        // Chemin absolu vers tessdata
        string tessDataPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tessdata");

        using (var engine = new TesseractEngine(tessDataPath, "fra+eng", EngineMode.Default))
        {
            engine.SetVariable("load_system_dawg", false);
            engine.SetVariable("load_freq_dawg", false);

            // Charger l'image pour Tesseract
            using (var img = Pix.LoadFromFile(imagePath))
            {
                using (var page = engine.Process(img))
                {
                    // Charger l'image pour dessiner avec ImageSharp
                    using (var image = Image.Load(imagePath))
                    {
                        // --- AJOUT DU TEXTE EN ARRIÈRE-PLAN ---
                        if (!string.IsNullOrEmpty(watermarkText))
                        {
                            // 1. Définir la police. Ici on utilise Arial, taille 72. 
                            // (Si Arial n'est pas dispo sur ton OS, utilise SystemFonts.Families.First())
                            Font font = SystemFonts.CreateFont("Arial", 72, FontStyle.Bold);

                            // 2. Définir la couleur : Gris avec 40% d'opacité (0.4f)
                            Color watermarkColor = Color.Gray.WithAlpha(0.4f);

                            // 3. Configurer les options de texte pour le centrer parfaitement
                            var textOptions = new RichTextOptions(font)
                            {
                                Origin = new PointF(image.Width / 2f, image.Height / 2f),
                                HorizontalAlignment = HorizontalAlignment.Center,
                                VerticalAlignment = VerticalAlignment.Center
                            };

                            // 4. Dessiner le texte
                            image.Mutate(ctx => ctx.DrawText(textOptions, watermarkText, watermarkColor));
                        }
                        // --------------------------------------

                        using (var iter = page.GetIterator())
                        {
                            iter.Begin();

                            do
                            {
                                string word = iter.GetText(PageIteratorLevel.Word);

                                if (!string.IsNullOrEmpty(word) &&
                                    word.IndexOf(textToFind, StringComparison.OrdinalIgnoreCase) >= 0)
                                {
                                    if (iter.TryGetBoundingBox(PageIteratorLevel.Word, out var rect))
                                    {
                                        const float padding = 5f;

                                        float x = Math.Max(0, rect.X1 - padding);
                                        float y = Math.Max(0, rect.Y1 - padding);

                                        float width = Math.Min(image.Width - x, rect.Width + padding * 2);
                                        float height = Math.Min(image.Height - y, rect.Height + padding * 2);

                                        var rectangle = new RectangleF(x, y, width, height);

                                        image.Mutate(ctx => ctx.Draw(Color.Red, 3f, rectangle));
                                    }
                                }
                            } while (iter.Next(PageIteratorLevel.Word));
                        }

                        // Sauvegarder le résultat final
                        image.Save(outputPath);
                        Console.WriteLine($"Traitement terminé. Image sauvegardée dans : {outputPath}");
                    }
                }
            }
        }
    }
}