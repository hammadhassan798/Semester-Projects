#include<iostream>

using  namespace std;
string  stateofpool(long v,int p1,int p2,float h );            //prototype
int main()
{
    long volume;
    int p1,p2;
    float h;
    string result;
    cout<<"Enter volume of the pool in liters :";
    cin>>volume;
    cout<<"Enter the flow rate of the first pipe per hour :";
    cin>>p1;
     cout<<"Enter the flow rate of the second pipe per hour :";
    cin>>p2;
    cout<<"Enter hours that the worker is absent : ";
    cin>>h;
   result= stateofpool(volume,p1,p2,h);
   cout<<result<<endl;
   return 0;
}
string stateofpool(long v,int p1,int p2,float h )
{
    int totalfilledper;
    int totalfilled;
    int p1fill;
    int p2fill;
    totalfilled=(p1+p2)*h;
    totalfilledper=((p1*h+p2*h)*100)/v;
    p1fill=((p1*h)/((p1+p2)*h))*100;
    p2fill=(p2*h)/((p1+p2)*h)*100;
    int totalflow=(p1+p2)*h;
    if(totalflow>=v)
    {
        
         return to_string(h)+"Pool is filled ";
    }
    if(totalflow<v)
    {
        return "The pool is  "+to_string(totalfilledper)+ " % full.pipe 1 :"+ to_string(p1fill)+" %. pipe 2:" + to_string(p2fill)+" %";
    }
    


}
