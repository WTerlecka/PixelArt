
using Spectre.Console;

class Program
{
    static void Main()
    {
        bool running = true;

        while (running)
        {
            AnsiConsole.Clear();

            AnsiConsole.Write(
                new FigletText("Pixel Studio")
                    .Centered()
                    .Color(Color.Cyan));

            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[yellow]Wybierz opcję:[/]")
                    .AddChoices(
                        "1. Rysunek - Serce",
                        "2. Rysunek - Dom",
                        "3. Rysunek - Szachownica",
                        "4. Losowy obraz",
                        "5. Wyjście"));

            switch (choice)
            {
                case "1. Rysunek - Serce":
                    DrawHeart();
                    break;

                case "2. Rysunek - Dom":
                    DrawHouse();
                    break;

                case "3. Rysunek - Szachownica":
                    DrawCheckerboard();
                    break;

                case "4. Losowy obraz":
                    DrawRandom();
                    break;

                case "5. Wyjście":
                    running = false;
                    continue;
            }

            AnsiConsole.MarkupLine(
                "\n[grey]Naciśnij dowolny klawisz...[/]");
            Console.ReadKey();
        }
    }

    static void DrawHeart()
    {
        var canvas = new Canvas(20, 12);

        for (int y = 0; y < 12; y++)
        {
            for (int x = 0; x < 20; x++)
            {
                double nx = (x - 9.5) / 8.0;
                double ny = (y - 5.0) / 5.0;

                double formula =
                    Math.Pow(nx * nx + ny * ny - 1, 3)
                    - nx * nx * Math.Pow(ny, 3);

                if (formula <= 0)
                    canvas.SetPixel(x, y, Color.Red);
            }
        }

        AnsiConsole.Write(canvas);
    }

    static void DrawHouse()
    {
        var canvas = new Canvas(25, 15);

        // Dach
        for (int i = 0; i < 8; i++)
        {
            canvas.SetPixel(12 - i, i, Color.Red);
            canvas.SetPixel(12 + i, i, Color.Red);
        }

        // Ściany
        for (int y = 7; y < 14; y++)
        {
            for (int x = 5; x < 20; x++)
            {
                if (x == 5 || x == 19 || y == 13)
                    canvas.SetPixel(x, y, Color.Yellow);
            }
        }

        // Drzwi
        for (int y = 10; y < 14; y++)
        {
            for (int x = 11; x < 14; x++)
                canvas.SetPixel(x, y, Color.Blue);
        }

        AnsiConsole.Write(canvas);
    }

    static void DrawCheckerboard()
    {
        var canvas = new Canvas(20, 10);

        for (int y = 0; y < 10; y++)
        {
            for (int x = 0; x < 20; x++)
            {
                Color color = (x + y) % 2 == 0
                    ? Color.White
                    : Color.Blue;

                canvas.SetPixel(x, y, color);
            }
        }

        AnsiConsole.Write(canvas);
    }

    static void DrawRandom()
    {
        var canvas = new Canvas(30, 15);
        var random = new Random();

        Color[] colors =
        {
            Color.Red,
            Color.Green,
            Color.Blue,
            Color.Yellow,
            Color.Purple,
            Color.Cyan
        };

        for (int y = 0; y < 15; y++)
        {
            for (int x = 0; x < 30; x++)
            {
                if (random.Next(100) < 35)
                {
                    canvas.SetPixel(
                        x, y,
                        colors[random.Next(colors.Length)]);
                }
            }
        }

        AnsiConsole.Write(canvas);
    }
}

