#include<iostream>
using namespace std;
int voldimir(string year,int holiday,int h );//prototype
main(){
    string year;
    int holiday,h;
    int result;
    cout<<"Enter the type of year (leap/normal) :";
    cin>>year;
    cout<<"Enter number of holidays : ";
    cin>>holiday;
    cout<<"Enter number of weekends : ";
    cin>>h;
    result=voldimir(year,holiday,h);//function calling
    cout<<result;
}
int voldimir(string year,int holiday,int h )
{
int weekends=(48);
 float play;
float sofia=(3.0/4.0)*(weekends-h);//time spent in sofia got by subtracting total weekend to hometown
float playinholiday=(2.0/3.0)*holiday;
play=(sofia+h+playinholiday);
if(year=="leap")//for leap year 
{
    play=(play+(0.15*weekends))-2;
}

  return play;



}