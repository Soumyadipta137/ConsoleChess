//Program.cs
using System.Diagnostics;
using System.Text;

class GameLoop
{
    static List<ColourText> colouredText = new();
    public static Stopwatch stopwatch;public static int screen = 1;
    public static Stopwatch[] PlayerTimer = [new(),new()];
    public static string[] playerName = ["PLAYER1","PLAYER2"];
    public static int[] playerScore = [0,0];
    public static (int w,int h) Size = (50,50*2/5+1);
    public static (int x,int y) pos = ((Console.WindowWidth-Size.w)/2,(Console.WindowHeight-Size.h)/2);
    public static void init()
    {
        stopwatch = new Stopwatch();
        Console.SetCursorPosition(0,0);
        for(int i = 0;i<pos.y+Size.h;i++){Console.WriteLine();}
        Console.Write(new string(' ',pos.x+Size.w));
        Console.OutputEncoding = Encoding.UTF8;
        Console.Clear();Console.CursorVisible=false;

        colouredText.Add( new ColourText(500));
        colouredText[0].SetChromaticOscillator((128,0,0),(255,128,0));
        colouredText[0].Box("╭─╮│╯─╰│",(Size.w-4,Size.h-3),[pos.x+2,pos.y+2],15);

        colouredText.Add( new ColourText(500));
        colouredText[1].SetChromaticOscillator((255,0,0),(255,128,0));
        colouredText[1].Box("╔═╗║╝═╚║",Size,[pos.x,pos.y],15);

        colouredText.Add(new ColourText(1000));
        colouredText[2].SetChromaticOscillator((150,150,0),(100,255,0));
        colouredText[2].FrontText("\x1b[1m\x1b[4m");colouredText[2].EndText("\x1b[22m\x1b[24m\x1b[39m");
        colouredText[2].Write("CONSOLE CHESS♟ ",[pos.x+(Size.w-14)/2,pos.y+1],0.5);

        ChessBoard.InitialSetup((pos.x+Size.w/2-3*4,pos.y+7));
        colouredText.Add( new ColourText(5000));
        colouredText[3].SetChromaticOscillator((50,50,50),(200,200,200));
        colouredText[3].Box("┏━┓┃┛━┗┃",(3*8+4,10),[pos.x+Size.w/2-3*4-2,pos.y+6],0);

        colouredText.Add(new ColourText(1000));
        colouredText[4].SetChromaticOscillator((0,0,0),(50,50,50));
        colouredText[4].Write("",[pos.x+(Size.w-14)/2,pos.y+1],0.5);

        colouredText.Add(new ColourText(1000));
        colouredText[5].SetChromaticOscillator((255,255,255),(200,200,200));
        colouredText[5].Write("",[pos.x+(Size.w-14)/2,pos.y+1],0.5);

        stopwatch.Start();
        PlayerTimer[0].Start();
    }
    public static void Loop(int timer,int fps)
    {
        long start = stopwatch.ElapsedMilliseconds;
        long next = 1000/fps;
        while (stopwatch.ElapsedMilliseconds < timer || timer<0)
        {
            if(stopwatch.ElapsedMilliseconds-start > next)
            {
                next += 1000/fps;
                int ret = Update(stopwatch);
                if (ret ==-1)
                {
                    break;
                }
                else if(ret == 1)
                {
                    screen=2;
                    Console.Clear();
                    colouredText[3].Box("┏━┓┃┛━┗┃",(3*8+4,6),[pos.x+Size.w/2-3*4-2,pos.y+8],0);
                    Console.Clear();
                    Console.SetCursorPosition(pos.x+Size.w/2-10,pos.y+Size.h/2);
                    Console.Write(playerName[ChessBoard.playerNo].PadLeft(10+playerName[ChessBoard.playerNo].Length/2));
                    Console.SetCursorPosition(pos.x+Size.w/2-7,pos.y+Size.h/2+1);
                    Console.Write("is The Winner");
                    colouredText.RemoveAt(5-ChessBoard.playerNo);
                }
            }
        }
    }
    public static int Update(Stopwatch stopwatch)
    {
        if (Console.KeyAvailable)
        {
            ConsoleKeyInfo key = Console.ReadKey(true);
            ChessBoard.Update(key);
            playerScore[0]=ChessBoard.CalcScore(0);playerScore[1]=ChessBoard.CalcScore(1);
            if(key.Key == ConsoleKey.Escape){return -1;}
        }

        if (screen == 1)
        {
            Console.ResetColor();
            Console.SetCursorPosition(pos.x+4,pos.y+Size.h-4);
            Console.Write("\x1b[38;2;0;200;215m\x1b[3m\x1b[4m"+playerName[0].PadRight(20)+"\x1b[23m\x1b[24m/\x1b[1m"+playerScore[0].ToString().PadLeft(2)+"\x1b[22m");
            Console.SetCursorPosition(pos.x+27,pos.y+Size.h-4);
            Console.Write($"{(PlayerTimer[0].ElapsedMilliseconds/3600000).ToString().PadLeft(2,'0')}:{(PlayerTimer[0].ElapsedMilliseconds/60000%60).ToString().PadLeft(2,'0')}:{(PlayerTimer[0].ElapsedMilliseconds/1000%60).ToString().PadLeft(2,'0')}".PadLeft(19));
            string CapturesString="";foreach(Piece piece in ChessBoard.CapturedPeices[0]){CapturesString+=piece.CapturedSymbol()+" ";}
            CapturesString = CapturesString.PadRight(42);
            colouredText[4].Write(CapturesString,[pos.x+4,pos.y+Size.h-3]);
            Console.ResetColor();

            Console.SetCursorPosition(pos.x+23,pos.y+4);
            Console.Write("\x1b[38;2;0;100;180m\x1b[1m"+playerScore[1].ToString().PadRight(2)+"\x1b[22m\x1b[4m/\x1b[3m"+playerName[1].PadLeft(20)+"\x1b[23m\x1b[24m");
            Console.SetCursorPosition(pos.x+4,pos.y+4);
            Console.Write($"{(PlayerTimer[1].ElapsedMilliseconds/3600000).ToString().PadLeft(2,'0')}:{(PlayerTimer[1].ElapsedMilliseconds/60000%60).ToString().PadLeft(2,'0')}:{(PlayerTimer[1].ElapsedMilliseconds/1000%60).ToString().PadLeft(2,'0')}".PadRight(19));
            CapturesString="";foreach(Piece piece in ChessBoard.CapturedPeices[1].Reverse<Piece>()){CapturesString+=piece.CapturedSymbol()+" ";}
            CapturesString = CapturesString.PadLeft(42);
            colouredText[5].Write(CapturesString,[pos.x+4,pos.y+3]);
            
            ChessBoard.Refresh(stopwatch);
            for(int i = 0; i < 2; i++){foreach(Piece piece in ChessBoard.CapturedPeices[i])
            {
                if(piece is King)
                {
                    ChessBoard.playerNo=i;
                    return 1;
                } 
            }}
        }
        if(screen == 2)
        {
            if (ChessBoard.playerNo == 0)
            {
                Console.ResetColor();
                Console.SetCursorPosition(pos.x+4,pos.y+Size.h-4);
                Console.Write("\x1b[38;2;0;200;215m\x1b[3m\x1b[4m"+playerName[0].PadRight(20)+"\x1b[23m\x1b[24m/\x1b[1m"+playerScore[0].ToString().PadLeft(2)+"\x1b[22m");
                Console.SetCursorPosition(pos.x+27,pos.y+Size.h-4);
                Console.Write($"{(PlayerTimer[0].ElapsedMilliseconds/3600000).ToString().PadLeft(2,'0')}:{(PlayerTimer[0].ElapsedMilliseconds/60000%60).ToString().PadLeft(2,'0')}:{(PlayerTimer[0].ElapsedMilliseconds/1000%60).ToString().PadLeft(2,'0')}".PadLeft(19));
                string CapturesString="";foreach(Piece piece in ChessBoard.CapturedPeices[0]){CapturesString+=piece.CapturedSymbol()+" ";}
                CapturesString = CapturesString.PadRight(42);
                colouredText[4].Write(CapturesString,[pos.x+4,pos.y+Size.h-3]);
            }
            else if (ChessBoard.playerNo == 1)
            {
                Console.SetCursorPosition(pos.x+23,pos.y+4);
                Console.Write("\x1b[38;2;0;100;180m\x1b[1m"+playerScore[1].ToString().PadRight(2)+"\x1b[22m\x1b[4m/\x1b[3m"+playerName[1].PadLeft(20)+"\x1b[23m\x1b[24m");
                Console.SetCursorPosition(pos.x+4,pos.y+4);
                Console.Write($"{(PlayerTimer[1].ElapsedMilliseconds/3600000).ToString().PadLeft(2,'0')}:{(PlayerTimer[1].ElapsedMilliseconds/60000%60).ToString().PadLeft(2,'0')}:{(PlayerTimer[1].ElapsedMilliseconds/1000%60).ToString().PadLeft(2,'0')}".PadRight(19));
                string CapturesString="";foreach(Piece piece in ChessBoard.CapturedPeices[1].Reverse<Piece>()){CapturesString+=piece.CapturedSymbol()+" ";}
                CapturesString = CapturesString.PadLeft(42);
                colouredText[4].Write(CapturesString,[pos.x+4,pos.y+3]);    
            }
        }
        foreach(ColourText c in colouredText){c.Refresh(stopwatch);}
        return 0;
    }

    public static void End()
    {
        stopwatch.Stop();
        Console.SetCursorPosition(0,pos.y+Size.h+1);
        Console.Write("\x1b[0m");Console.CursorVisible=true;
        Console.WriteLine("Program Ran for "+stopwatch.ElapsedMilliseconds/(double)1000+"sec");
    }
}

class Manager
{
    static void Main()
    {
        GameLoop.init();
        GameLoop.Loop(-1,60);
        GameLoop.End();
    }
}