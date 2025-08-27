#include<iostream>
using namespace std;
main(){
//declaration
int sum;
int sides;
//value shows on console
cout<<"Enter number of sides in polygon:";
//initialization
cin>>sides;
//calculation
sum=(sides-2)*180;
//output
cout<<"The sum of internal angles of a "<<sides<<"-sided polygon is :"<<sum <<" degrees";
}