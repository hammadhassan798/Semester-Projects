#include<iostream>
using  namespace std;
string tens(int num);           //prototypes
string words(int num);

int main()
{
    int num;
    string result;
    cout<<"Enter a number: ";
    cin>>num;
    if(num<=19 && num>0)
    {
        result=tens(num);                                   //function calling 
    }
    else if(num>19 && num<100)
    {
    result=words(num);
    cout<<result;
    }
    else
    {
        result="Number is not in range !";
    }
    cout<<result<<endl;
    return 0;
}

    
string tens(int num)
{                                                               //make a function for 1 to 19 
    if(num==0)
    {
        return "ZERO";
    }
    if(num==1)
    {
        return"ONE";
    }
    if(num==2)
    {
        return "TWO";
    }
    if(num==3)
    {
      return "THREE";
    }
    if(num==4)
    {
        return "FOUR";
    }
    if(num==5)
    {
        return "FIVE";
    }
    if(num==6)
    {
        return "SIX";
    }
    if(num==7)
    {
        return "SEVEN";
    }
    if(num==8)
    {
        return "EIGHT";
    }
    if(num==9)
    {
        return "NINE";
    }
    if(num==10)
    {
        return "TEN";
    }
    if(num==11)
    {
        return "ELEVEN";
    }
    if(num==12)
    {
        return "TWELVE";
    }if(num==13)
    {
        return "THIRTEEN";
    }if(num==14)
    {
        return "FOURTEEN";
    }if(num==15)
    {
        return "FIVETEEN";
    }if(num==16)
    {
        return "SIXTEEN";
    }if(num==17)
    {
        return "SEVENTEEN";
    }if(num==18)
    {
        return "EIGHTEEN";
    }if(num==19)
    {
        return "NINETEEN";
    }
    return "";

   
}
    

 string words(int num)    //make a function of tens and extract the first and last digit afetr extract first didgit its english will be printed 
 {
    string result="";
    int first =num/10;
     int last=num%10;       //after extracting last digit pas it to tens so it act like tens function
    if(num>19)
    {
        
        if(first==2)
        {
            result= "twenty";
        }
        if(first==3)
        {
            result= "thirty";
        }
        if(first==4)
        {
            result= "forty";
        }
        if(first==5)
        {
            result= "fifty";
        }
        if(first==6)
        {
            result= "sixty";
        }
        if(first==7)
        {
            result= "sevety";
        }
        if(first==8)
        {
            result= "eightty";
        }if(first==9)
        {
            result= "ninty";
        }
       
         
        if (last>0)
        {
            result+= "-" + tens(last);
        }
        return result;
    }
 }