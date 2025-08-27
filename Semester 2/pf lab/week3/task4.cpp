#include<iostream>
using namespace std;
main(){
//declaration
float i;
int p;
int imposter;
//input
cout<<"Enter imposter count :";
cin>>i;
//input
cout<<"Enter player count :";
cin>>p;
//calculation
imposter=100*(i/p);
//desire output
cout<<"Chance of being an imposter :"<<imposter<<"%";
}