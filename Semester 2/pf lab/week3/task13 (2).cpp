#include<iostream>
using namespace std;
main(){
int num;
int sum=0;
cout<<"Enter 5-digit number:";
cin>>num;
sum+=num%10;
num=num/10;
sum+=num%10;
num=num/10;
sum+=num%10;
num=num/10;
sum+=num%10;
num=num/10;
sum+=num%10;
cout<<"Sum of 5 integers is :"<<sum;
}