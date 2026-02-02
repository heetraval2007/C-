using System;
class GetElement{
	static void Main(){
		int sum=0;
		Console.Write("Enter Size of Array");
		int size=Convert.ToInt32(Console.ReadLine());
		Console.WriteLine("Size of Array is: {0}",size);
		int[] arr=new int[size];
		Console.WriteLine("Enter an Element of Array:");
		for (int i=0;i<arr.Length;i++){
			//Console.Write("\t");
			arr[i]=Convert.ToInt32(Console.ReadLine());
			sum+=arr[i];
		}
		Console.WriteLine("Sum:{0}",sum);
	}
}