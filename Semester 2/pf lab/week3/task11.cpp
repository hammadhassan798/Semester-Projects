#include<iostream>
using namespace std;
main(){
    //declaration
int age;
int moved;
int result;
int final;
//initialization
cout<<"Enter the person's age :";
cin>>age;
cout<<"Enter the number of times they have moved :";
cin>>moved;
//calculation
result=moved+1;
final=age/result;
//output
cout<<"Average number of years lived in the house in the same house :"<<final;
}

