namespace CSProject2
{
	internal class Program
	{
		//메인		=> 기반이 되는 공간!
		//프로그램	=> 전자 계산기가 진행하는 함수 f(x) 묶음
		//									Function => 기능
		//									길찾기(목표) => 목표를 향한 길찾기!
		//									공격(누구) => 누구를 때리기!
		//									f()
		static void Main()
		{
			PrintScreen.조작키 input = PrintScreen.조작키._지정되지않은키;

            //if 메뉴가 눌리지 않았다면
            //while 메뉴가 눌리지 않은 동안에
            
			do
			{ 
			//그리기 전에 지우고!
			Console.Clear();
            //화면을 그린다!
			PrintScreen.업데이트();
			//입력을 한다!
			input = PrintScreen.인풋키보드();
			PrintScreen.Input(input);
			}
			while (input != PrintScreen.조작키.메뉴);
        }

		static void ReferenecType_ValueType()
		{
			//PrintScreen.ShowTitle();


			float savedTime = 180f, initialTime = -5f;
			//TimePassded는 "실제 값"이 들어가는 공간!
            float timePassed;
			timePassed = initialTime;

			//구조체는 " 값 타임" 입니다!
			//구조채에다가 다른 구조체를 대입(=)하는 경우에도
			//복사가 일어난다!
			//실제 값을 저장하는 용도!

			CCDuration shieldCharge = new() { type = CrowdControl.Stun, time = 1.75f };
			CCDuration usingCC;
			usingCC = shieldCharge;

            //Unit과 CCDuration의 개념을 만들어 놓고 왔기 때문에!
            //복수 대상
			//Class는 참조타임 => 몬스터를 바라봐야 한다고나 => 원본을 대상으로 하는 경우!
			//												객체 단위의 무언가를 만들 때 사용한다!

            unit sona = new(), teemo = new();
			unit revengeTarget;
			revengeTarget = teemo;

			Console.WriteLine($"지난시간 : {timePassed}");
            Console.WriteLine($"군중제어 : {usingCC.time}");
            Console.WriteLine($"복수대상 : {revengeTarget.curHP}");

			timePassed += 15f;
			usingCC.time = 0.5f;
			revengeTarget.curHP = 1;

            Console.WriteLine($"지난시간 : {timePassed}");
            Console.WriteLine($"군중제어 : {usingCC.time}");
            Console.WriteLine($"복수대상 : {revengeTarget.curHP}");

            //원본을 따져봤을 때에 => float는 원본이 훼손 x, Init은 원손이 훼손
            //float는 =을 사용했을 때에 원본을 갖다 넣는 것이 아니라 원번에 있던 "값"을 가져다가 복사해온 것!
            //timepassed = initialTime < 이 타이밍!   
            //							  복사 한 번 하고 끝냈음!
            //timepassed = 10; 여기에 새로운 숫자를 넣는 것!
            //				timepassed에다가 새로운 값을 또 복사해서 넣을 뿐
            //				initialTime이 바뀌;지가 않는다!

            //revengeTarget =  teemo; < 이 타이밍!
            //							복사 한번 하고 끝냈음
            //revengeTarget =  sona;  < 여기에 새로운 유닛을 넣는 것!
            //								revengeTarget에다가 새로운 값을 복사해서 넣을 뿐
            //								teemo가 바뀌진 않는다
			//둘 다 복사라는 알겠어요. 구롬 뭘 복사해서 넣은거죠?
			//fioat, double, char, staing, long, short, byte, bool, int, => 기본자료형
			//																값타입
			//																실제 값을 바로 저장함
			//class << 아까전에 복사해봤더니 원본도 같이 바뀌었다는 거!
			//				복제가 일어나는 것 같진 않아요! => 그건 안 일어나는 것처럼 보일 뿐!
			//				대상을 복사를 하긴 해야하는데 복제를 하진 않는다    
			//				대상을 "찾는" 방법을 복사하는 방식!
			//				택배 => 저는 한 달에 한 번 씩 팹시 제로제로 220ml 박스 => 그건... 탄산수아냐?
			//				보내달라고 할 거잖아요? => 택배회사한테 " 제 집"을 알려줘야 하잖아요
			//				그럼 저도 제 집을 알아야 함, 택배회사도 제 집을 알아야 함'
			//				택배 회사한태 보내야 하니까 제가 제 집을 그대로 복제해가지고 택배 회사에 세워주기
			//				그냥 값이 아니라 사물같은 경우에는 원본에다가 하는 게 중요한거지
			//				택배 회사 앞에다가 지어놓은 새 집에 배달하는 건 의미가 x 내집엔 안오는걸
			//				어떻게 배달을 받고 계신가요? 어떻게 여러분들의 집을 택배회사에 알려줬을까?
			//				집을 내주는 게 아니라 => 집 주소를 준다
			//				내 집 위치를 알 수 있으니까 와 가지고 화염병을 던질 수 있다 ㅇㅇ
			//				주소를 쓰는 경우 : 참조타입
			//				사물을 하나 만들어놓고 그 위치만 기억해서 사용하기!
			
			//class : 참조타입  => 주소로 대상을 찾는 것! => 0번 = 없는 것! 
			//				unir RevengeTarget; < 복수대상
			//				
			//
			//
			//
            Console.WriteLine($"==========inspecting===========");
            Console.WriteLine($"조기시간 : {initialTime}");
            Console.WriteLine($"방패밀기 : {shieldCharge.time}");
            Console.WriteLine($"캡틴티모 : {teemo.curHP}");
        }
    }
}
