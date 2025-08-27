#include <iostream> 
using namespace std;
void status(int d,float a);
main(){
int number;
float number2;
cout<<"Enter the first number:";
cin>>number;
cout<<"Enter second number :";
cin>>number2;
status(number,number2);
}
void status(int d ,float a)
{
if(d==a)
{
cout<<"True";
}
if(d!=a)
{
cout<<"false";
}
}