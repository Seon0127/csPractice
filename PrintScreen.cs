using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

//메인화면을 그리는 함수는 이렇게 생겼을거야
delegate void MainScreenDrawingFunction();
delegate void OptionDrawingFunction(ref int select);
//선택지를 그리는 함수는 이렇게 생겼을거야
delegate void InputFunction(CSProject2.PrintScreen.조작키 입력된키, ref int selesc);
//입력을 받는 함수는 이렇게 생겼을 거야


namespace CSProject2
{
	internal class PrintScreen
	{
		//문장 한줄일지도?  몰?루
		//저장하는 공간! 을 만드는 방법!
		//뭘 저장하려고 하는지 / 무슨 이름으로 부를 것인지
		//   자료의 형태 
		//   자료형
		static string? 이름;
		static string? 클래스;


		static int 마스터 = 70;
		static int 배경음 = 70;
		static int 효과음 = 70;



		static int index = 0;


		static MainScreenDrawingFunction 본문그리기 = ShowTitle;

		static OptionDrawingFunction	 선택지그리기 = 타이틀;

		static InputFunction			 입력받기 = 타이틀입력;

        static void 타이틀화면으로()
        {
            본문그리기 = ShowTitle;
            선택지그리기 = 타이틀;
            입력받기 = 타이틀입력;
        }

        static void 환경설정으로()
        {
            본문그리기	= showOption;
            선택지그리기 = OptionMenu;
            입력받기		= OptionInput;
        }

		static void 소리설정화면으로()
		{
			본문그리기 = ShowSounds;
			선택지그리기 = SoundsMenu;
			입력받기 = SoundsInput;
        }

        public static void 업데이트()
		{
            본문그리기();
            선택지그리기(ref index);
		}

		public static void Input(조작키 입력된키)
		{
            입력받기(입력된키, ref index);
		}

		//프로그래밍에서 이름을 지을 때에
		//띄어쓰기가 안되니까 대신 => _를 쓰거나 
		//스페이스로 띄어쓰기를 하는 게 아니라 => Shift로 띄어쓰기를 한다!
		//캐릭터생성
		//캐릭터쌩성? 대문자가 안돼..
		//캐릭터_생성
		//마우스를 올리면 진명이 나옴 => 얘를 사용하려면 진명이 있어야 함!
		//public  : 공공의   << 누구든지 나에게 부탁할 수 있다!
		//private : 개인적인 << 남이 나한테 감히 명령으로 할 수 없는 것
		//			모든 기능에 기본 탑재!
		public static void ShowTitle()
		{
			//Background : 배경
			//배경 색깔!
			//Foreground : 앞면 => 글자
			//콘솔의        앞면색상은 콘솔색상에
			//Console => 제어판
			//Write => 글을 적다
			//Line => 한 줄
			//제어판에 글을 한 줄 적다
			//		의
			//		.
			//몬스터.공격(대상) 몬스터의 공격!
			녹색();
			Console.WriteLine("==============================");
			노랑();
			//한 줄 : Line => 없애보기!
			Console.Write("         MY ");
			빨강();
			Console.Write("FIRST ");
			파랑();
			Console.WriteLine("GAME        ");
			녹색();
			Console.WriteLine("==============================");
			색깔초기화();
		}

		static void showOption()
		{
			녹색();
			Console.WriteLine("Option");
			Console.WriteLine("==============================");
		}
		static void OptionMenu(ref int select)
		{
			Console.WriteLine("------------------");
			반짝한줄($"BMG		:◁  {배경음}%    ▷",select, 0);
			반짝한줄($"SFX		:◁  {효과음}%    ▷",select, 1);
			반짝한줄($"Master		:◁  {마스터}%    ▷",select, 2);
			녹색();
			Console.WriteLine("------------------");
			노랑();
			Console.WriteLine("------------------");
			녹색();
			Console.WriteLine("------------------");
			반짝한줄("Type", select, 3);
			녹색();
			Console.WriteLine("------------------");
			색깔초기화();
			반짝한줄("Exit", select, 4);
		}
		static void OptionInput(조작키 입력된키, ref int select)
		{
				bool 계속해야하는거니;
				계속해야하는거니 = 방향키(입력된키, ref select, 5);

			if (!계속해야하는거니)
			{
				switch (select)
				{
					case 0:
						break;
					case 1:
						break;
					case 2:
						break;
					case 3:
						소리설정화면으로();
						break;
					case 4:
						break;
					case 5:
						select = 1;
						타이틀화면으로();
						break;
					default:
						break;
				}
			}
		}

        static void ShowSounds()
        {
            녹색();
            Console.WriteLine("Option");
            Console.WriteLine("==============================");
        }
        static void SoundsMenu(ref int select)
        {
            반짝한줄("GamePlays,", select, 0);
            반짝한줄("Inputs,", select, 1);
            반짝한줄("Graphics", select, 2);
            반짝한줄("Sounds", select, 3);
            반짝한줄("Miscellaneous", select, 4);
            녹색();
            Console.WriteLine();
            색깔초기화();
            반짝한줄("Exit", select, 5);
		}
		static void SoundsInput(조작키 입력된키, ref int select)
		{
			switch (입력된키)
			{
				case 조작키.좌:
					switch (select)
					{
						case 0: 마스터--; break;
						case 1: 배경음--; break;
						case 2: 효과음--; break;
					}
					break;
				case 조작키.우:
                    switch (select)
                    {
                        case 0: 마스터++; break;
                        case 1: 배경음++; break;
                        case 2: 효과음++; break;
                    }
                    break;
			}
			if (!방향키(입력된키, ref select, 5))
			{
				switch (select)
				{
					case 3:
						break;
					case 4:
						select = 3;
						타이틀화면으로();
						break;
					default:
						break;
				}
			}
		}




		//자료형: 어자피 컴퓨터 안에 있는 모든 것은 0과 1일 거고
		//        0과 1의 뭉치를 어떻게 읽을 건지 선택한다
		//        bool byte short int long float double string => 기본자료형
		//        이것 말고도 저희가 직접 만든 웬만한 모든 ㄱ것들은 자료형으로 쓸 수 있습니다
		//        개념을 만들어 놓는 것들 enum clacc struct
		//		  내부 요소를 제가 설명해놓는 모든 것들은 => 자료형으로 저장할 수 있습니다
		//        함수도 자료형으로 저장할 수 있음

		//컴퓨터는 숫자로 읽고, 나는 글자로 읽을 수 있도록
		//글자를 숫자에 매핑해놓는 것!
		public enum 조작키
		{
            //enum에서 0부터 시작하니까 많은 분들이 마이너스를 신경 안쓰는데
            //enum은 ine자료형이랑 똑같다! -2147483648 ~ 2147483647
			//가끔씩은 -1이 "문제 생김" 이라고 표현하는 곳들도 많아요!
			_지정되지않은키 = -1,
            //컴퓨터가 봤을 때에는 숫자 x 45도 하면 각도가 됨
            //인간은 그냥 글자 봄 => 양쪽아 모두 이득이다
            우, 우상 , 상, 좌상, 좌, 좌하, 하, 우하,
				_방향키개수, 

				_시스템키시작 = 1000, // enum은 숫자를 할당하는 거니까 여러분들이 직접 쓸 수도 있다!
				
				확인, 취소,
				메뉴,
				_시스템키끝,
				_시스템키개수 = _시스템키끝 - _시스템키시작 - 1 // 그냥 얘네들 전부 숫자니까 계싼도 돼요!
        }

		//모든키는 다 쓸수 있는 것은 아니고
		//특정한 키 중에 하나를 누르는 거다
		//키를 받아서 구분해보기!
		public static 조작키 인풋키보드()
		{
			ConsoleKeyInfo 입력한키;
			입력한키 = Console.ReadKey();
			//입력한키안에 정보가 있다
			//입력한 키에 따라서 다른 행동을 할 수 있도록 !
			//변경할 수 있도록 하기!
			//야구에는 포지션이 있다!
			//타자 <-> 투수 => 왼손이냐 오른손이냐가 좀 중요함!
			//상황에 따라서 타석을 바꾸는 경우 
			//스위치 히터라고 한다!
			//switch
			//머리통(조건)    
			//{
			//  몸통
			//}
			//상황 => Case 

			조작키 결과;

            //키 -> 어떤 기능에 해당하는지 연결했음!
            //A -> B 연결하는 것 자체를 맵 이라고 하기도 한다
            //매핑
            //키 매핑
            //switch(키) => 키에 따라 다른 행동!
            //(키)switch => 키에 따라 다른 값!
            결과 = (입력한키.Key) switch 
			{
                //                   또는!
				ConsoleKey.UpArrow or ConsoleKey.W											=>  조작키.상,
				ConsoleKey.DownArrow or ConsoleKey.S										=>	조작키.하,
				ConsoleKey.LeftArrow or ConsoleKey.A										=>	조작키.좌,
				ConsoleKey.RightArrow or ConsoleKey.D										=>	조작키.우,
                ConsoleKey.Enter or ConsoleKey.Spacebar or ConsoleKey.Tab or ConsoleKey.Z   =>  조작키.확인,
				ConsoleKey.Escape														    =>  조작키.메뉴,
                ConsoleKey.X																=>  조작키.취소,
				//무시
            };
			return 결과;
		}
        
        //변할 수 있는 것이 있다
        //어떨 때에는 이름, 어떨 때에는 클래스
        //변수 
        // f(x) = x * 2 + 3;
        // f(1923) = 3849 
		// f() = ??
        // 정보입력(인포메이션)
		//      class에 넣었던 변수 : 멤버변수 , 필트  
		//	   함수의 괄호에 넣어주는 변수 : 매개변수
		//       => 이 함수의 내부에서만 사용할 수 있어요!
		//정보입력된 결과물은 내가 보내줄게!
		//밖에서 알아서 써! => 함수를 발동하고 나면 결과물의 종류를 알려주기!
		//입력된 문장을 결과물로 내줄 거임 => string
		//결과물로 "돌려준다" return 반환값!
		//가죽 호랑이()
		//이름 인간()
			static string? 정보입력(string 질문내용)

		{
            노랑();
			//f(x, z) = x + 2 * z + 3
			//Append          : 글에 덧붙이다  ★★★★
			//Concatenate     : 연결하다      ★★★★
			//gkatnslRk
			//사용하고 있는 모든 기능은 f(x) = x + 1의 형태를 취한다
			Console.Write(질문내용 + " : ");
            입력창색깔();
			//정보입력을 통해서 어디로 정보를 내보내주는가? 라고ㅓ 하는걸
			//딱 정할수가 없다!!!!
			//결과물도 목적지가 "변할 수 있다"
			//목적지를 제가 미리 적을 수 없으면 어떻게 해야 할까?
			//몬스터 때리는 기능을 만든다면 => 특정 몬스터를 대상으로 제작할 수는 x
			//2026년 12월 15일 3시 12분 28초에 마을 앞에 소환된 슬라임을 때리는 기능
			//게임을 만들면서 -> 섭종하는 타이밍까지 알아야 함 => 예언자??!?
			//잠깐동안 얘를 저장해놓을 공간이 필요해요!
			//              변수
			//변수는 기본적으로 { 안에 } 본인의 영토에서만 살아갈 수 있어요!
			//이 밖으로는 못나가!!
			//이 신구가 영생을 살면 문제가 뭘까
			//         v 이 친구는 어디 안까지만 가능한가
			string? 입력한내용;
            입력한내용 = Console.ReadLine();
            색깔초기화();
            //계산이 끝났는데 뭐.... 더 잴 필요 있나?
            //리턴을 하는 것 = 여기서 함수를 끝내겠다!
			//                    답안을 입력하는 상황!
            return 입력한내용; // 리턴을 하는 타이밍 = 계산이 끝나서 이거 받아!
        }

		//				반짝한줄(숫자 , 숫자 , 글자)
		static void 반짝한줄(string sentence, int selectedNumber, int highlightNumber)
            { 
			//	선택된			빛나는 숫자가 동일하면 빛나게
		if (selectedNumber == highlightNumber) 선택색깔();
		else			색깔초기화();
        Console.WriteLine(sentence);
            색깔초기화();
			}

		//	f(x) = x + 1
		//	f(1) = 1 + 1 = 2
		//	1 = 2
		//	매개변수에다가 뭔갈 넣으면 원본이 들어가는 것은 x
		//	int a = 3;
		//	int b = a;

		// b++;

		//이 때의 b의 값은? 4
		//이 때의 a의 값은? 3
		//이 친구가 "참고" 였으면 좋겠다
		//				Reference
		//								원본을 그대로 가져라 => 이 안쪽에서 select를 바꾸면 원본도 바뀌어요!
		static void 타이틀(ref int select)
		{
			반짝한줄("[           시작하기            ]", select, 0);
			반짝한줄("[           환경설정            ]", select, 1);
			반짝한줄("[           게임종료            ]", select, 2);
		}

		static void 타이틀입력(조작키 입력된키, ref int select)
		{
			bool 계속해야하는거니;

			계속해야하는거니 = 방향키(입력된키, ref select, 2);

			if (!계속해야하는거니)
			{
                switch (select)
                {
                    case 0:
                        break;
                    case 1:                        
						select = 5;
						환경설정으로();
                        break;
                    case 2:
                        break;
                    default:
                        break;
                }
            }
		}



		static bool 방향키(조작키 입력된키, ref int select, int 최댓값)
        {
			switch(입력된키)
			{
				case 조작키.상:
					select = Math.Max(select - 1, 0);
					return true;
				
				case 조작키.하:
                    select = Math.Min(select + 1, 최댓값);
					return true;

                case 조작키.확인:
					return false; //하루종일은 할 수 
                default:
                    return false;
            }
}


        static void 색깔초기화()
		{
            Console.ResetColor();
        }

		static void 입력창색깔()
		{
			Console.BackgroundColor = ConsoleColor.White;
			Console.ForegroundColor = ConsoleColor.Black;

		}

		static void 선택색깔()
		{
			Console.BackgroundColor = ConsoleColor.White;
			Console.ForegroundColor = ConsoleColor.DarkYellow;

		}

		static void 녹색()
		{
			Console.ForegroundColor = ConsoleColor.DarkGreen;
		}
		static void 노랑()
		{
			Console.ForegroundColor = ConsoleColor.Yellow;
		}
		static void 빨강()
		{
			Console.ForegroundColor = ConsoleColor.DarkRed;
		}
		static void 파랑()
		{
			Console.ForegroundColor = ConsoleColor.Blue;
		}
	}
}
