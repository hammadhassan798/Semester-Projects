#include<iostream>
using namespace std;
float totalincome(string,int,int );
main(){
    string screening;
    int row,column;
    float result;
    cout<<"Enter the screening type (Premiere/Normal/Discount) :";
    cin>>screening;
    cout<<"Enter the number of rows : ";
    cin>>row;
    cout<<"Enter the number of colums : ";
    cin>>column;
    result=totalincome(screening,row,column);
    cout<<result;

}
float totalincome(string screening,int row,int column)
{
    float total;
    if(screening=="Premiere")
    {
       total=row*column*(12.00);      
    }
    if(screening=="Normal")
    {
        total=row*column*(7.50);
    }
    if(screening=="Discount")
    {
        total=row*column*(5.00);
    }
    return total;
} 