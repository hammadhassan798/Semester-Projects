#include <iostream>
using namespace std;
int checkspeed(int speed);    //PROTOTYPE
int main()
    {
	//initialization
        int speed;
	cout<<"Enter speed of the vehicle: ";
	cin>>speed;
	//calling function
	checkspeed(speed);
    }
       int checkspeed(int speed)
    {
	if(speed>100)
	{
	cout<<"Halt.....YOU WILL BE CHALLANED";
	}
	if(speed<=100)
       {
  	cout<<"Perfect!....YOU ARE GOING GOOD ";
       }
   }