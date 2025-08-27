#include<iostream>
using namespace std;
int pet(int holidays);//prototype
int main (){
	//initialization
	int holidays;
	cout<<"Enter the holidays : ";
	cin>>holidays;
	pet(holidays);
            }
       //defination
int pet(int holidays)
{
	  int rem;
	  rem =365-holidays;
	  int play;
	  play= rem*63+holidays*127;
	  int game;	   
	  game =30000-play;
	  int hours;
	  int minutes;
	 hours=game/60;
	 minutes =game%60;
     if(game<30000 && hours>0 && minutes>0)
	    {
                 cout<<"tom sleep well"<<endl<<hours<<"hours and"<<minutes<<"minutes less for play ";
	     }
    if(game>=30000||hours<0||hours<0)
	{
	     cout<<"tom will run away"<<endl<<hours<<"hours and "<<minutes<<"minutes for play ";
	}
}