#include<iostream>
using namespace std;
main (){
int num;
float sum;
cout<<"Enter a 4-digit number :";
cin>>num;
if(num<=999||num>10000)
{
cout<<"Enter valid";
}
sum+=num%10;
num=num/10;
sum+=num%10;
num=num/10;
sum+=num%10;
num=num/10;
sum+=num%10;
cout<<"Sum of the individual digits:"<<sum;
}

