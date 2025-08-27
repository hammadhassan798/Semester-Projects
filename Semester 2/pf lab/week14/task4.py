def counter(number):
      count=0
      while num!=0:
        count=count+1
        num=int(number//10)
        return count
      
def status(number):
    sum=0
    nume=counter(number)
    while(nume!=0):
      sum+=number//10
    return sum

number=int(input("Enter a numbe r"))
result=status(number)
if(result%2==0):
    print("Evenish")

else :
    print("Oddish")    
 
   







    
      