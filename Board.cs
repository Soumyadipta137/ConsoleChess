//Board.cs

// I use board[x,y] so its fine as long as you dont initialize a whole board at once using nested 
// array then the layout is flipped as internally its[row,col]

//board[0,0] -> topLeft white
using System.Diagnostics;

public static class ChessBoard
{
    public class Position
    {
        public int x = 0;
        public int y = 0;
        public Position(int x, int y){ this.x = x; this.y = y;}
    }

    static public Position diff(Position a,Position b){return new Position(a.x - b.x, a.y - b.y);}
    static public (int left,int top) boardPosition;
    static public List<Piece>[] CapturedPeices = new List<Piece>[2];
    static public Piece[,] board = new Piece[8,8];
    static private Position SelectionBox = new Position(-1,-1);
    static private Position[] HighlightBox = [new Position(4,7),new Position(4,0)];
    static public int playerNo = 0;//0 -> White, 1 -> Black
    static public bool isPlayerWhite =>playerNo==0?true:false;
    static private bool draw = true;

    static ChessBoard(){CapturedPeices[0] = new();CapturedPeices[1] = new();}

    static private void TogglePlayerNo(){if (playerNo==0){playerNo=1;}else if(playerNo==1){playerNo=0;}}
    static public int CalcScore(int number)
    {
        List<Piece> pieces = CapturedPeices[number];
        int score = 0;
        foreach(Piece peice in pieces){score+=peice.Value;}
        return score;
    }
    static private bool Move(Position start,Position end)
    {
        if(board[start.x,start.y] is null || (board[start.x,start.y].IsWhite ^ isPlayerWhite)){;}
        else if(board[end.x,end.y] is null)
        {
            if(board[start.x,start.y].IsMovable(end))
            {
                bool clearPath = true;
                List<Position> points = board[start.x,start.y].PathBoxes(end);
                foreach(Position p in points){if(board[p.x,p.y] is not null){clearPath=false;}}
                if(clearPath){
                    (board[start.x,start.y],board[end.x,end.y])=(board[end.x,end.y],board[start.x,start.y]);
                    board[end.x,end.y].Position = end;
                    return  true;
                }   
            }
        }
        else
        {
            if((board[end.x,end.y].IsWhite ^ board[start.x,start.y].IsWhite) && board[start.x,start.y].IsCapturable(end))
            {
                bool clearPath = true;
                List<Position> points = board[start.x,start.y].PathBoxes(end);
                foreach(Position p in points){if(board[p.x,p.y] is not null){clearPath=false;}}
                if (clearPath)
                {
                    CapturedPeices[playerNo].Add(board[end.x,end.y]);
                    CapturedPeices[playerNo].Sort((a,b)=>b.Value.CompareTo(a.Value));
                    (board[end.x,end.y],board[start.x,start.y])=(board[start.x,start.y],null);
                    board[end.x,end.y].Position = end;
                    return  true;
                }
            }
        }
        return false;
    }
    static public void InitialSetup((int left,int top) boardPos)
    {
        boardPosition = boardPos;
        bool isWhite = true;
        for(int k = 0; k < 2; k++)
        {
            isWhite= !isWhite;
            int a = isWhite?-1:1;int b = isWhite?7:0;   //Logic to handle both Black and White in 2 loop iterations
            for(int i =0;i<8;i++){board[i,a*1+b] = new Pawn(isWhite,new Position(i,a*1+b));}//Pawn
            board[1,b] = new Knight(isWhite,new Position(1,b));board[6,b] = new Knight(isWhite,new Position(6,b));//Knight at 1,6
            board[0,b] = new Rook(isWhite,new Position(0,b));board[7,b] = new Rook(isWhite,new Position(7,b));//Rook at 0,7
            board[2,b] = new Bishop(isWhite,new Position(2,b));board[5,b] = new Bishop(isWhite,new Position(5,b));//Bishop at 2,5
        }
        board[3,0] = new Queen(false,new Position(3,0));//black Queen -> 3,0 (Queen in their own colour)
        board[3,7] = new Queen(true,new Position(3,7));//white Queen -> 3,7 (Queen in their own colour)
        board[4,0] = new King(false,new Position(4,0));//black King -> 3,0 (King in opposite colour)
        board[4,7] = new King(true,new Position(4,7));//white King -> 3,0 (King in opposite colour)
    }

    static public void Update(ConsoleKeyInfo key)
    {
        draw = true;
        if(key.Key == ConsoleKey.Spacebar)
        {
            if(SelectionBox.x==-1 || SelectionBox.y == -1){SelectionBox.x = HighlightBox[playerNo].x;SelectionBox.y = HighlightBox[playerNo].y;}
            else if(SelectionBox.x==HighlightBox[playerNo].x && SelectionBox.y==HighlightBox[playerNo].y){SelectionBox = new Position(-1,-1);}
            else
            {
                bool successfulMove = Move(SelectionBox,HighlightBox[playerNo]);
                if(successfulMove)
                {
                    GameLoop.PlayerTimer[playerNo].Stop();
                    TogglePlayerNo();
                    GameLoop.PlayerTimer[playerNo].Start();
                }
                SelectionBox = new Position(-1,-1);
            }
        }
        else if(key.Key == ConsoleKey.A){if(HighlightBox[playerNo].x>0){HighlightBox[playerNo].x-=1;};}
        else if(key.Key == ConsoleKey.W){if(HighlightBox[playerNo].y>0){HighlightBox[playerNo].y-=1;};}
        else if(key.Key == ConsoleKey.S){if(HighlightBox[playerNo].y<7){HighlightBox[playerNo].y+=1;};}
        else if(key.Key == ConsoleKey.D){if(HighlightBox[playerNo].x<7){HighlightBox[playerNo].x+=1;};}
        else   {draw=false;}
    }

    static public void Refresh(Stopwatch stopwatch)
    {
        if (draw || stopwatch.ElapsedMilliseconds%2000<500)
        {
            draw=false;
            for (int y = 0; y < 8; y++)
            {
                for (int x = 0; x < 8; x++)
                {
                    int[] fgColour=[255,255,255], bgColour;string piece = "   ";
                    bgColour = (x + y) % 2 == 0?[235,235,235] : [210,210,210];
                    if(ChessBoard.HighlightBox[ChessBoard.playerNo].x==x && ChessBoard.HighlightBox[ChessBoard.playerNo].y==y){bgColour=[220,220,255];}
                    else if(ChessBoard.SelectionBox.x==x && ChessBoard.SelectionBox.y==y){bgColour = [220,255,220];}
                    if(board[x,y] is not null)
                    {
                        fgColour = board[x,y].IsWhite?[255,245,200]:[0,0,0];
                        piece=" "+board[x, y].Symbol+" ";
                    }
                    ColourText.ColourWriter(piece,fgColour,bgColour,[boardPosition.left+3*x,boardPosition.top+y]);
                }
            }
        }
        Console.ResetColor();
    }
}

    