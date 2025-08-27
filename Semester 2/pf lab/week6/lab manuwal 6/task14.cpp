#include<iostream>
using namespace std;
string calculateCost(float budget,string category,int numpeople);
main(){
    float budget;
    string category;
    int numpeople;
    string result;
    cout<<"Enter the budget : ";
    cin>>budget;
    cout<<"Enter the number of people in group : ";
    cin>>numpeople;
    cout<<"Enter the category (VIP/Normal ) : ";
    cin>>category;
    result=calculateCost(budget,category,numpeople);
    cout<<result;
}

string calculateCost(float budget,string category,int numpeople)
{
    float left;
    float price;
    float difference;
    float transport;
    if((numpeople>=1  && numpeople<=4))
    {  
         transport=budget-(budget*0.75);
    }
    if(numpeople>=5 && numpeople<=9)
    {
         transport=budget-(budget*0.6);
    }
    if(numpeople>=10 && numpeople<=24)
    {
         transport=budget-(budget*0.5);
     }
     if(numpeople>=25 && numpeople<=49)
    {
         transport=budget-(budget*0.4);        
        }
     if(numpeople>=50 )
    {
         transport=budget-(budget*0.25); 
    }
    difference=budget-transport;
    if(category=="VIP")
    {
        price=numpeople*499.99;
    }
    if(category=="Normal")
    {
    price=numpeople*299.99;
    }
    if(difference>price)
    {
        left=difference-price;
        return"Yes! you have "+ to_string(left)+" leva left .";
    }
    if(difference<price)
    {
        left=(difference-price)*(-1);
         return"no ! you have "+ to_string(left)+" leva left .";
    }
}
   