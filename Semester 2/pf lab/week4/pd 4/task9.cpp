#include<iostream>
using namespace std;
int paper(int people,int tp);//prototype
int main()
      {  //initialization
	  int numberofpeople;
	  int rolls;
	 cout<<"Enter number of people: ";
	 cin>>numberofpeople;
       	cout<<"Enter number of rolls: ";
	 cin>>rolls;
	//caling a function
	 paper(numberofpeople,rolls);
      }
 	 
	//function definition
	int paper(int people,int tp)
   {
         int totalsheetsperday;
	 totalsheetsperday=people*57;
	 int day;
	 day=500*tp/totalsheetsperday;
        //condition
	if(day>0 && day<=14)
 	cout<<"your tp will only last "<<day<<"days,buy more!";
         if(day>15)
       cout<<"your tp will only last "<<day<<"days,no need to worry!";
         
   }
	 
	














