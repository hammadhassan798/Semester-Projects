#include<iostream>
#include<windows.h>
using namespace std;
void printmaze();           //prototypes
void move(int x,int y);
void gotoxy(int x,int y);
int  main()
	{
	  int x=28,y=2;
          system("cls");
	  printmaze();
	while(true)
     {
	while(y>=2 && y<11)
	{
	    move(x,y);
              y++;
	         
         }
       while(y<=11 && y>=2)
	{
	  move(x,y);
	   y--;
        }
     gotoxy(0,28);
       
      }
       }






void printmaze()//function for maze
          {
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





void gotoxy(int x,int y)//coordinate fixed function
		{
		COORD coordinates;
coordinates.X = x;
coordinates.Y = y;
SetConsoleCursorPosition(GetStdHandle(STD_OUTPUT_HANDLE),coordinates);
               }




void move(int x,int y)//for player
	{
	  gotoxy(x,y);
	   cout<<"M";
	   Sleep(500);
	  gotoxy(x,y);
	  cout<<" ";
       }
		




