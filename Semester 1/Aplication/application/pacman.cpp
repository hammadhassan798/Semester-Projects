#include<iostream>
#include<windows.h>
#include<ctime>                                                                   //include time library for random movement of food 
using namespace std;
void gotoxy(int x,int y);                               //create gotoxy function that help to go to specific location every time we want
char getCharAtxy(short int x, short int y);         //functionn for check the next space is empty or have food for player
void printG(); 
void eraseplayer();
void eraseEnemy();
void printenemy2();
void eraseEnemy2();
void moveEnemy2();
void printenemy3();
void eraseEnemy3();
void moveEnemy3();
void movePlayerleft();
void movePlayerright();
void movePlayerUp();
void movePlayerDown();
void printmacmaze();
void printenemy();
void moveEnemy();
void playerscore();
void playerfood();
void checkcollision();
int x=9,y=12,ex=4,ey=2;         //create global variables for player enmy 1,2,3 
string state="right";              //create states for three eenmy for its movement 
string state2="right";
string state3="Up";
int ex3=5,ey3=12;
int ex2=33,ey2=2;
int xf=5,yf=5;
int score=0;
main ()
{
    system("cls");
    system("Color 12");
    printmacmaze();
    while(1){
        gotoxy(ex,ey);                  //calling functions 
        printenemy();
        moveEnemy();
        printenemy2();
        moveEnemy2();
        printenemy3();
        moveEnemy3();
        printG();
        playerfood();
        playerscore();
        srand(time(0));                                 //used for create random movement of food 
     if(GetAsyncKeyState(VK_LEFT))
     { 
       movePlayerleft();
     }
     if(GetAsyncKeyState(VK_RIGHT))
     {
      movePlayerright();
     }
     if(GetAsyncKeyState(VK_DOWN))
     {
        movePlayerDown();
     }
     if(GetAsyncKeyState(VK_UP))
     {
        movePlayerUp();
     }
     Sleep(50);
     checkcollision();
    
     }


}
void movePlayerleft()
{
    if(getCharAtxy(x-1,y)==' '|| getCharAtxy(x-1,y)=='*')
    {               //check the platyer position when left key entered by user 
        if(x>4)
        {
            
        eraseplayer();
        x--;
        printG();
        }
    }
}
void movePlayerright()
{
    if(getCharAtxy(x+1,y)==' ' || getCharAtxy(x+1,y)=='*')
    {
     if(x<33)               //check position when  right key entered by user 
     {
         eraseplayer();
        x++;
        printG(); 
     }     
   
    
    }
    
}

void printG()
{
    
     gotoxy(x,y);
     cout<<"P";
    
}
void eraseplayer()
{
      gotoxy(x,y);
      cout<<"  ";
}
void printenemy()
{
 
   cout<<" G";
}
void eraseEnemy()
{
    gotoxy(ex,ey);
    cout<<"  ";
}
void moveEnemy()
{
    int finalex=ex,finaley=ey;          //create another variable that stores ememys variable and after that it checks its vlue 
        eraseEnemy();                       
        if(state=="right")
        {
            finalex++;
        }
        if(state=="left")
        {
           finalex--;      //check if there is other enemy before move but it is not necessary 
        }
        if((finalex==ex2 && finaley==ey2) || (finalex ==ex3 && finaley==ey3))
        {
    	            //we make it empty to  check if any ghost is present next to it 
        }
        else {

             if(state=="right" )//we move the player to right till the bounddry reached it is done by addding 1 in ex 
        {
            if(ex<33)
        {
            ex++;
        }
        else             //when boundry reached enemy should move onestep to down and afterthat decreament of 1 in x till left boundry
           {
              ey++;
             state="left";
           }
          
        }
           else if(state=="left")
           {
            if(ex>4)
            {
                ex--;
            }
            else{
                ey++;
                state="right";
            }
           
           }
         if( ey>12)
        {
            ex=4;
            ey=2;
            state="right";
        }
           gotoxy(ex,ey);
           if(getCharAtxy(ex,ey)==' ')
            {
                printenemy();
            }
        }
       
 }  
 void moveEnemy2() //this is similar to 1st enemy but it will move horizontal 
 {
    eraseEnemy2();
    if(state2=="left")
    {
        if(ex2>4 )
        {
            ex2--;
            
        }
        else
        {
         ey2--;
         state2="right";
        }
       
    }
     else if(state2=="right")
       {
        if(ex2<33)
        {
            ex2++;
        }
        else
        {
            ey2--;
            state2="left";
        }
       } 
       if(ey2<2)
       {
        ex2=33;
        ey2=2;
        state="left";
       }
    printenemy2();
 }//enemy3 move verticallly  
 void moveEnemy3(){
        eraseEnemy3();
        if(state3=="Up")
        {
            if(ey3>2)
            {
                ey3--;
            }
            else
            {
                state3="Down";
            }
        }
        else if(state3=="Down")
        {
            if(ey3<12)
            {
                ey3++;
            }
            else
            {
                state3="Up";
            }
        }
        // if(state3=="Up")
        // {
        //     if(ey3<2)
        //     {
        //         ey3=12;
        //         state3="Down";
        //     }
        // }
        printenemy3();
 }
void movePlayerUp()
{
   if(getCharAtxy(x,y-1)==' ' || getCharAtxy(x,y-1)=='*')
 
    {
        eraseplayer();
         y--;
        printG();
        
    }
}
void movePlayerDown()
{
    if(getCharAtxy(x,y+1)==' ' || getCharAtxy(x,y+1)=='*')
   {
     eraseplayer();
     y++;
     printG();
   }
}
char getCharAtxy(short int x, short int y)

{

CHAR_INFO ci;

COORD xy = {0, 0};

SMALL_RECT rect = {x, y, x, y};

COORD coordBufSize;

coordBufSize.X = 1;

coordBufSize.Y = 1;

return ReadConsoleOutput(GetStdHandle(STD_OUTPUT_HANDLE), &ci, coordBufSize, xy, &rect) ? ci.Char.AsciiChar
: ' ';

}
void gotoxy(int x,int y)
{
    COORD coordinates;
     coordinates.X = x;
     coordinates.Y = y;
      SetConsoleCursorPosition(GetStdHandle(STD_OUTPUT_HANDLE),coordinates);

}

void printmacmaze(){
    cout<<R"(
  #####################################
  ##                                 ##
  ##                                 ##
  ##                                 ## 
  ##                                 ##
  ##                                 ##
  ##                                 ## 
  ##                                 ##
  ##                                 ##
  ##                                 ## 
  ##                                 ##
  ##                                 ## 
  ##                                 ##
  #####################################

                                      )";

}
void printenemy2()
{
    gotoxy(ex2,ey2);
    cout<<" G2";
}
void eraseEnemy2(){
    gotoxy(ex2,ey2);
    cout<<"   ";
}
void printenemy3(){
    gotoxy(ex3,ey3);
    cout<<" G3";
}
void eraseEnemy3(){
    gotoxy(ex3,ey3);
    cout<<"   ";
}
void checkcollision(){
    if((x==ex && y==ey) || (x==ex2 && y==ey2) || (x==ex3 && y==ey3))
    {
        gotoxy(15,5);
        cout<<"Game   Over ";
        gotoxy(0,20);
        exit(0);
    }
}
void playerfood(){
        gotoxy(xf,yf);
        cout<<"*";
        if(x==xf && y==yf)
        {
            gotoxy(xf,yf);
            cout<<"  ";
           score++;
            xf=rand() % 30 +3;
            yf=rand() % 10 +3;
           
           
        }
}
void playerscore()
{
    gotoxy(0,15);
    cout<<"Score : "<<score<<endl;
    
   
}