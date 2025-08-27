#include <iostream>
using namespace std;
main(){
//declaration
int n;
float w;
float h;
//initialization 
float squarewall;
cout<<"Number of square wall (in meters):";
cin>>squarewall;
cout<<"Width of the single wall (in meters):";
cin>>w;
cout<<"Height of the single wal (in meters):";
cin>>h;
//formula to otain how many wals we can paint 
n=squarewall/(w*h);
cout<<"Number of walls you can paint:"<<n;
}