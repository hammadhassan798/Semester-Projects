#include<iostream>
using namespace std;
main(){
//declaration
float acceleration ;
float time;
float initialvelocity;
float finalvelocity;
//taking input from user
cout<<"Enter acceleration :";
cin>>acceleration;
//taking input from user
cout<<"Enter initial velocity :";
cin>>initialvelocity;
//taking input from user
cout<<"Enter time :";
cin>>time;
//calculation
finalvelocity=initialvelocity+(acceleration*time);
//desire output
cout<<"Final velocity in (m/s) :"<<finalvelocity;
}