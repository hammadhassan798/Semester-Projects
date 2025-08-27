#include<iostream>
using namespace std;
string checkposition(int h,int x ,int y);
main(){
    int h,x,y;
    string result;
    cout<<"Enter height : ";
    cin>>h;
    cout<<"Enter x coordinate : ";
    cin>>x;
    cout<<"Enter y coordinate : ";
    cin>>y;
    result=checkposition(h,x,y);
    cout<<result;
}
string checkposition(int h,int x ,int y)
{
    string state="Outside";
    if((x>=0 && x<=3*h)&&(y>=0 && y<=h ))//check for lower boxes three boxes 3h maximum height is h
    {
        if((x==0 || x==3*h) || (y==0 ||y==h))//check if border
        {
            state = "border";
        }
        else
        state ="inside";
    }
   else if((x>=h && x<=2*h)&&(y>=h && y<=2*h ))//for middle 2h because 2 boxes maximum height is 2h
    {
        if((x==h || x==2*h) || (y==h ||y==2*h))//check for border
        {
            state = "border";
        }
        else
        state ="inside";
    }
   else if((x>=0 && x<=2*h)&&(y>=2*h && y<=4*h ))//for top maximum height is 4h 
    {
        if((x==0 || x==2*h) || (y==2*h ||y==4*h))
        {
            state = "border";
        }
        else
        state ="inside";
    }
    
    return state;
}