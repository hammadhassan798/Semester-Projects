#include <iostream> 
using namespace std;
void vote(int a);
 main() {
int age;
cout<<"Enter your age:";
cin>>age;

if(age>=18)
{
vote(age);
}
if(age<18)
cout<<"not eligible";
}
void vote(int a)
{
cout<<"You are eiligible for vote";
}
