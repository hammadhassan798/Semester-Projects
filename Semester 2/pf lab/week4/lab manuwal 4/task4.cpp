#include <iostream> 
using namespace std;
void add(int a,int b);
void mult(int a ,int b);
void sub(int a,int b);
void divi(float a,int b);
 main() {
char state;
int a;
float b;
cout<<"Enter first number:";
cin>>a;
cout<<"Enter second number:";
cin>>b;
cout<<"Enter an oprator(+,-,/,*)";
cin>>state;
if(state=='+')
{
add(a,b);
}
else if(state=='-')
{
sub(a,b);
}
else if(state=='*')
{
mult(a,b);
}
else
{
divi(a,b);
}
}
void add(int a ,int b)
{
float result;
result=a+b;
cout<<"Sum of these numbers are :"<<result;
}
void mult(int a ,int b)
{
int result;
result=a*b;
cout<<"Multiplied of these number is :"<<result;
}
void sub(int a,int b)
{
int result;
result=a-b;
cout<<"Difference of two numbers are:"<<result;
}
void divi(float a ,int b)
{
float result ;
result =a/b;
cout<<"Division of two number are :"<<result;
}