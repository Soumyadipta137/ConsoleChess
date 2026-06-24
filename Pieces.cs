//Piece.cs
using System.Drawing;

public class Piece
{
    public bool Move = true;
    virtual public int Value => 0;
    public bool IsWhite{get;private set;}
    virtual public char Symbol => IsWhite?' ':' ';

    private ChessBoard.Position _position = default;
    public ChessBoard.Position Position
    {
        get{return _position;}
        set{_position = new ChessBoard.Position(value.x,value.y);}
    }

    public Piece(bool isWhite,ChessBoard.Position pos)
    {
        IsWhite = isWhite;
        Position = pos;
    }
    virtual public char CapturedSymbol()
    {
        char ret;
        if(IsWhite){IsWhite=false;ret = Symbol;IsWhite=true;}
        else{ret = Symbol;}
        return ret;
    }
    public virtual bool IsMovable(ChessBoard.Position pos){return true; }
    public virtual bool IsCapturable(ChessBoard.Position pos){return IsMovable(pos); }
    public virtual List<ChessBoard.Position> PathBoxes(ChessBoard.Position pos)
    {
        List<ChessBoard.Position> points =  new();
        var d = ChessBoard.diff(pos,Position);
        ChessBoard.Position dirn = new(Math.Sign(d.x),Math.Sign(d.y));
        for(int i = 1; i < Math.Max(Math.Abs(d.x), Math.Abs(d.y)); i++){points.Add(new(Position.x+i * dirn.x,Position.y+ i * dirn.y));}
        return points;
    }
}

class Pawn: Piece
{
    override public char Symbol => IsWhite?'♙':'♟';
    override public int Value => 1;
    public bool FirstMove{get;private set;}
    public Pawn(bool isWhite,ChessBoard.Position pos,bool firstMove = true) : base(isWhite,pos){this.FirstMove = firstMove;}

    public override bool IsMovable(ChessBoard.Position pos)
    {
        var d = ChessBoard.diff(pos,Position);
        if(d.x == 0)
        {   
            if (d.y == (IsWhite?-1:1)){if(Move){FirstMove=false;};return true;}
            if (FirstMove && d.y == 2*(IsWhite?-1:1)){if(Move){FirstMove=false;};return true;}
        }
        return false;
    }

    public override bool IsCapturable(ChessBoard.Position pos)
    {
        var d = ChessBoard.diff(pos,Position);
        return d.x*d.x==1 && d.y == (IsWhite?-1:1);
    }
}

class Knight: Piece
{
    override public char Symbol => IsWhite?'♘':'♞';
    override public int Value => 3;
    public Knight(bool isWhite,ChessBoard.Position pos) : base(isWhite,pos){;}

    public override bool IsMovable(ChessBoard.Position pos)
    {
        var d = ChessBoard.diff(pos,Position);
        return d.x*d.x + d.y*d.y == 5;     // perfect for (dx,dy) = (1,2) or (2,1) (+/-) the L shaped movement
    }
    public override List<ChessBoard.Position> PathBoxes(ChessBoard.Position pos){return new List<ChessBoard.Position>();}

}

class Rook: Piece
{
    override public char Symbol => IsWhite?'♖':'♜';
    override public int Value => 5;
    public Rook(bool isWhite,ChessBoard.Position pos) : base(isWhite,pos){;}

    public override bool IsMovable(ChessBoard.Position pos)
    {
        var d = ChessBoard.diff(pos,Position);
        return (d.x*d.y == 0) && d.x != d.y;     // for all 4way boxes
    }
}

class Bishop: Piece
{
    override public char Symbol => IsWhite?'♗':'♝';
    override public int Value => 3;
    public Bishop(bool isWhite,ChessBoard.Position pos) : base(isWhite,pos){;}

    public override bool IsMovable(ChessBoard.Position pos)
    {
        var d = ChessBoard.diff(pos,Position);
        return d.x*d.x == d.y*d.y && d.x*d.y != 0;     // for all diagonal boxes
    }

}

class Queen: Rook
{
    override public char Symbol => IsWhite?'♕':'♛';
    override public int Value => 9;

    public Queen(bool isWhite,ChessBoard.Position pos) : base(isWhite,pos){;}

    public override bool IsMovable(ChessBoard.Position pos)
    {
        var d = ChessBoard.diff(pos,Position);
        return (d.x*d.x == d.y*d.y && d.x*d.y !=0) || base.IsMovable(pos);  // for all diagonal boxes + 4way
    }

}

class King: Piece
{
    override public char Symbol => IsWhite?'♔':'♚';
    override public int Value => 0;
    public King(bool isWhite,ChessBoard.Position pos) : base(isWhite,pos){;}

    public override bool IsMovable(ChessBoard.Position pos)
    {
        var d = ChessBoard.diff(pos,Position);
        return d.x*d.x <2 && d.y*d.y <2 && (d.x!=0 || d.y != 0);    // for either move in x  or y  or both by 1 in +/- dirn
    }

}