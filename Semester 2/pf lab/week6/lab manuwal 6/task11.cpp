#include<iostream>
using namespace std;
string checkspeed(float);
main(){
    float velocity;
    string result;
    cout<<"Enter the speed : ";
    cin>>velocity;
    result=checkspeed(velocity);
    cout<<result;
}
string checkspeed(float speed)
{
    string state="";
    if(speed<=10)
    {
        state="slow";
    }
    if(speed>10 && speed<=50)
    {
        state="Average";
    }
    if(speed>50 && speed <=150)
    {
        state="Fast";
    }
    if(speed>150 && speed <=1000)
    {
        state="ultra_fast";
    }
    return state;
}