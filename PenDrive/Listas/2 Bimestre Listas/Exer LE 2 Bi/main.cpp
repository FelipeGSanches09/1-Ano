#include <iostream>

int main(int argc, char** argv) {
	float j,c,cont;
	int ano;
	j= 1.1;
	c= 1.7;
	ano = 0;
	while (j<c){
		j= j+0.03;
		c= c+0.02;
		ano = ano +1;	
	}
	printf ("Em %i anos Chico sera menor que Juca." ,ano);
	
	return 0;
}
