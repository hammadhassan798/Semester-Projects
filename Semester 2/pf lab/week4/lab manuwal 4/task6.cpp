#include <iostream> 
using namespace std;
void status(int num);
 main() {
int num;
cout<<"Enter yur number:";
cin>>num;
status(num);
}
void status(int num)
{
if(num>50)
{
cout<<"You are pass";
}
if(num<=50)
{
cout<<"you are fail";
}
}