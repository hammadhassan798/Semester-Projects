#include<iostream>
using namespace std;
main(){
//declaration
float pound;
float costofbag;
float costperpound;
float costpersquarefet;
float areainsquarefet;
//initialization
cout<<"Enter the size of the fertilizers bag in pounds:";
cin>>pound;
cout<<"Enter the cost of the bag:$";
cin>>costofbag;
cout<<"Enter the area in square feet that can be covered by the bag :";
cin>>areainsquarefet;
//calculation 
costperpound=costofbag/pound;
costpersquarefet=pound*areainsquarefet;
//result
cout<<"Cost of the fertilizers per pound:$"<<costperpound<<endl;
cout<<"Cost of the fertilizers per square foot :$"<<costpersquarefet;
}