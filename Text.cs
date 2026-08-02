//Text.cs
using System.Diagnostics;

public class ColourText
{
    public static void ColourWriter(string str,int[] fRgb,int[] bRgb = null,int[] leftTop = null)
    {//Shifts red to yellow
        if(leftTop is not null){Console.SetCursorPosition(leftTop[0],leftTop[1]);}
        if (bRgb is not null){Console.Write($"\x1b[48;2;{bRgb[0]};{bRgb[1]};{bRgb[2]}m");}
        Console.Write($"\x1b[38;2;{fRgb[0]};{fRgb[1]};{fRgb[2]}m"+str);
    }
    public static void ColourShifter(string str,int[] fRgb,int[] bRgb = null,int[] leftTop = null)
    {// Shifts red to Yellow
        for(int i= 0; i < str.Length; i++){
            ColourWriter(str.Substring(i,1),[fRgb[0],(fRgb[1]+10*i)%256,fRgb[2]],bRgb,[leftTop[0]+i,leftTop[1]]);
        }
    }
    private int mode = 0; public bool bgNegate;
    private (int left,int top)_Position;public (int left,int top) Position
    {
        set{_Position.left=Math.Abs(value.left);_Position.top =Math.Abs(value.top);}
        get{return _Position;}
    }
    public (int r,int g,int b) Fg1{get;private set;}
    public (int r,int g,int b) Fg2{get;private set;}
    public string text{get;set;} 
    private double counter = 0;
    private (int width,int height) Size = (0,0);
    private double range = 1.0;private int timeperiod;
    private string[] endpointText = ["",""];
    public ColourText(int timeperiod = 1000){this.timeperiod = timeperiod;}
    public void FrontText(string str){endpointText[0]=str;}
    public void EndText(string str){endpointText[1]=str;}
    public int[] PositionFunction(int i)
    {
        if (mode == 0){return [Position.left+i,Position.top];}
        else if(mode  == 1)
        {
            if     (0<=i && i<Size.width-1)                                           {return[Position.left + i,Position.top];}
            else if(Size.width-1<=i && i<Size.height+Size.width-2)                    {return[Position.left+Size.width-1,Position.top+i-Size.width+1];}
            else if(Size.height+Size.width-2<=i && i<Size.height+2*Size.width-3)    {return[Position.left+2*Size.width+Size.height-i-3,Position.top+Size.height-1];}
            else if(Size.height+2*Size.width-3<=i && i<2*(Size.height+Size.width)-4){return[Position.left,Position.top+2*(Size.height+Size.width)-4-i];}
            else return [0,0];
        }
        else{return [0,0];}
    }
    public void SetChromaticOscillator((int r,int g,int b) fg1,(int r,int g,int b) fg2,bool isBgNegate = false)
    {
        this.mode = 0;//BichromaticOscilator
        this.Fg1 = fg1; this.Fg2 = fg2; this.bgNegate = isBgNegate;
    }
    public void Write(string str,int[] leftTop = null,double range = 1.0,int align = 0)
    {
        if(leftTop is not null){Position = (leftTop[0],leftTop[1]);}
        else{Position = Console.GetCursorPosition();}
        this.text = str;this.range = range;
        if(align==1){Position = ((Console.WindowWidth-text.Length)/2,Position.top);}
        else if(align==2){Position = (Console.WindowWidth-text.Length,Position.top);}
    }
    public void Box(string str,(int width,int height) size,int[] leftTop = null,int range = 1)
    {
        Size = size;
        char[] arr = str.ToCharArray();
        str = arr[0]+new string(arr[1],Size.width-2)+arr[2]+new string(arr[3],Size.height-2)+arr[4]+new string(arr[5],Size.width-2)+arr[6]+new string(arr[7],Size.height-2);
        Write(str,leftTop,2*range);
        mode = 1;
    }
    private void ChromaticOscillatorTestApplier()
    {
        double a=0;int[] bg = null;
        for(int i= 0; i < text.Length; i++)
        {
            if(this.text.Length>1){a = i*range/(text.Length-1);}
            double c = (255 - Math.Abs(((int)((counter + a)*255) % 510) - 255))/(double)255;
            (int r,int g,int b) colour = ((int)(Fg1.r*(1-c) + Fg2.r*c),(int)(Fg1.g*(1-c) + Fg2.g*c),(int)(Fg1.b*(1-c) + Fg2.b*c));
            if(this.bgNegate){bg = [255 -colour.r,255 -colour.g,255 -colour.b];}
            ColourWriter(text.Substring(i,1),[colour.r,colour.g,colour.b],bg,PositionFunction(i));
        }
    }
    public void Refresh(Stopwatch stopwatch)
    {
        Console.Write(endpointText[0]);
        counter = (double)stopwatch.ElapsedMilliseconds/timeperiod;
        if(mode == 0 || mode == 1){ChromaticOscillatorTestApplier();}

        Console.Write(endpointText[1]);
    }
}
