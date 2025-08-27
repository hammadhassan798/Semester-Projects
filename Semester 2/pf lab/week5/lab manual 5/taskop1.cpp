#include<iostream>
#include<cmath> //math library
using namespace std;
int minimum(int num1,int num2); //prototype
int main(){
    int num1,num2;
    cout<<"Enter first number :";
    cin>>num1;
    cout<<"Enter second number : ";
    cin>>num2;
    cout<<"The minimum of "<<num1 <<"and"<<num2 <<"is21"<<minimum(num1,num2);
   
}
int minimum(int num1,int num2) //calling a function in user defined function
{
     int result;
     result=min(num1,num2);
     return result;
}
