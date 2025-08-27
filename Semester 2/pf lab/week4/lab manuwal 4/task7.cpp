#include <iostream> 
using namespace std;
void state(int num);
main(){
int num;
cout<<"Enter a number :";
cin>>num;
state(num);
}
void state(int num)
{
if(num%2==0)
{
cout<<"Number is even ";
}
if(num%2!=0)
{
cout<<"odd number ";
}
}