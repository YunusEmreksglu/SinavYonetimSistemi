using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SorumlulukSınavı_Deneme2
{
	class OrtakSinavOgrenci
	{
		public string ilk()
		{
			string yazi = "<!DOCTYPE html>" +
			"<html>" +
			"<head>		" +
			"" +
			"<meta charset = 'utf-8'>" +
			"" +
			" <meta name = 'viewport' content = 'width=device-width, initial-scale=1'>" +
			"	<title> PDF </title>" +
			"	<link rel = 'preconnect' href = 'https://fonts.googleapis.com'>	" +
			"   <link rel = 'preconnect' href = 'https://fonts.gstatic.com' crossorigin>" +
			"		<link href = 'https://fonts.googleapis.com/css2?family=Rubik&display=swap' rel = 'stylesheet'>" +
			"		   		" +
			"   <style type = 'text/css'>" +
			"   *{" +
			"padding:0;" +
			"margin:0;" +
			"font-family:'Rubik', sans-serif;	" +
			"}	" +
			"" +
			"body {" +
			"" +
			"color:var(--primary-text-color);		" +
			"line-height:154%;	" +
			"}	" +
			"" +
			"		.main{	" +
			"width:900px;" +
			"height:1200px;" +
			"background:#fff;" +
			"margin:0 auto;" +
			"" +
			"		    display:block;" +
			"}	" +
			"" +
			"		/* Başlık Bölümü */" +
			"" +
			"		.titleSection{" +
			"width:100%;" +
			"height:11.5%;" +
			"display:flex;" +
			"justify-content:center;" +
			"align-items:flex-end;" +
			"}	" +
			"" +
			"		.titleText{" +
			"text-align:center;	" +
			"flex-direction:column;" +
			"}	" +
			"" +
			"		.titleText h4{" +
			"font-size:13.5px;	" +
			"" +
			"}	" +
			"" +
			"		.titleText p{" +
			"margin-top:10px;		" +
			"font-size:13px;		" +
			"}	" +
			"" +
			"		/* Tablo Bölümü */" +
			"" +
			"		.tabloSection{" +
			"width:100%;" +
			"height:81%;" +
			"display:flex;" +
			"justify-content:center;" +
			"}	" +
			"" +
			"		.container{" +
			"width:95%;" +
			"height:auto;" +

            "margin-bottom:30px;" +
            "}	" +
			"" +
			"table{" +
			"text-align:center;	" +
			"border:1px solid black;	" +
			"" +
			"}	" +
			"" +
			"th{	" +
			"border:1px solid black;	" +
			"padding:2px;" +
			"}	" +
			"" +
			"td{	" +
			"border:1px solid black;	" +
			"padding:2px;" +
			"font-size:11px;		" +
			"font-weight:bold;	" +
			"padding-top:5px;		" +
			"padding-bottom:5px;	" +
			"		" +
			"" +
			"		}		" +
			"" +
			"		.lesson{" +
			"padding-right:88px;	" +
			"padding-left:88px;	" +
			"padding-top:5px;		" +
			"padding-bottom:5px;	" +
			"}	" +
			"		.history{" +
			"padding-right:40px;	" +
			"padding-left:40px;	" +
			"}	" +
			"		.time{	" +
			"padding-right:35px;	" +
			"padding-left:35px;	" +
			"}	" +
			"" +
			"		/* İsim Bölümü */" +
			"" +
            "		.lastSection{" +
            "width:900px;" +
            "height:7.5%;" +
            "display:flex;" +
            "justify-content:center;" +
            "}	" +
            "" +
            "		.container-name{" +

            "height:50px;" +
            "display:flex;" +
            "justify-content:flex-end;" +

                 "}	" +
            "" +
            "		.nameText{" +
            "font-size:13px;		" +
            "text-align:right;		" +
            "margin-right:10%;		" +


            "}	" +
            "		.myatay{" +
            "text-align:center;		" +


            "}	" +
            "" +
            "	</style>	" +
            "</head> 	";
            return yazi;
		}
		public string baslık(string DonemB,string SinavD)
		{
			string yazi = "<body>" +
			
			"<div class='main'>" +
			"	<div class='titleSection'>" +
			"		<div class='titleText'>" +
			"		  <h4>ABDURRAHMAN VE NERMİN BİLİMLİ MESLEKİ VE TEKNİK ANADOLU LİSESİ</h4>" +
			"		  <p>"+ DonemB + " EĞİTİM ÖĞRETİM YILI<br>" +
			"		   "+SinavD.Split('.')[0]+".DÖNEM " + SinavD.Split('.')[1] + ".ORTAK SINAV PROGRAMI</p>" +
			"	    </div>" +
			"	</div>";
			return yazi;

		}

		public string TablaB()
		{
			string yazi = "<center> <div class='tabloSection'> " +
					"<div class='container'>	 " +
                    "	<table style='width:800px;height:900px '>	 " +
					"		<tr> " +
					"		  <th> " +
					"SIRA " +
					"		  </th> " +
					" " +
					"		  <th colspan = '5' class='lesson'>	 " +
					"		  	DERS " +
					"		  </th> " +
					" " +
					"		  <th> " +
					"		  	SINIFLAR		 " +
					"		  </th> " +
					" " +
					"		  <th class='history'> " +
					"		  	TARİH " +
					"		  </th> " +
					" " +
					"		  <th colspan = '2' class='time'>	 " +
					"		  	SAAT " +
					"		  </th> " +
					"	    </tr> ";
			
			return yazi;
		}

		public string Tablo(string siralama,string ders, string Sınıf,string tarih,string saat,string renk)
        {
			string yazi="<tr>"+
					"<td bgcolor='" + renk + "'>" + siralama + "</td>" +
					"<td colspan='5' bgcolor='" + renk + "'>" + ders + "</td>" +
					"<td bgcolor='" + renk + "'>" + Sınıf + "</td>" +
					"<td bgcolor='" + renk + "'>" + tarih + "</td>" +
					"<td bgcolor='" + renk + "'>" + saat .Split('|')[0]+ "</td>" +
					"<td bgcolor='" + renk + "'>" + saat.Split('|')[1] + "</td>"+
					"</tr>";
			return yazi;
        }

		public string son(string mudur)
        {
		string yazi= "</table>"+
				"</div>"+
				"</div>"+
				"</center><div class='lastSection'><div class='container-name'><div class='nameText'><br><br><span  class='myatay' >" + mudur + "<br>Okul Müdürü</span></div></div></div>" +
				"</div>"+
				"</body>"+
				"</html>";
		return yazi;


		}

    }

	class OrtakSinavOgretmenKomisyon
	{
		public string ilk()
		{
			string yazı = "<!DOCTYPE html>" +
			"<html>" +
			"<head>		" +
			"" +
			"<meta charset = 'utf-8'>" +
			"" +
			" <meta name = 'viewport' content = 'width=device-width, initial-scale=1'>" +
			"	<title> PDF </title>" +
			"	<link rel = 'preconnect' href = 'https://fonts.googleapis.com'>	" +
			"   <link rel = 'preconnect' href = 'https://fonts.gstatic.com' crossorigin>" +
			"		<link href = 'https://fonts.googleapis.com/css2?family=Rubik&display=swap' rel = 'stylesheet'>" +
			"		   		" +
			"   <style type = 'text/css'>" +
			"   *{" +
			"padding:0;" +
			"margin:0;" +
			"font-family:'Rubik', sans-serif;	" +
			"}	" +
			"" +
			"body {" +
			"" +
			"color:var(--primary-text-color);		" +
			"line-height:154%;	" +
			"}	" +
			"" +
			"		.main{	" +
			"width:900px;" +
			"height:1200px;" +
			"background:#fff;" +
			"margin:0 auto;" +
			"" +
			"		    display:block;" +
			"}	" +
			"" +
			"		/* Başlık Bölümü */" +
			"" +
			"		.titleSection{" +
			"width:100%;" +
			"height:11.5%;" +
			"display:flex;" +
			"justify-content:center;" +
			"align-items:flex-end;" +
			"}	" +
			"" +
			"		.titleText{" +
			"text-align:center;	" +
			"flex-direction:column;" +
			"}	" +
			"" +
			"		.titleText h4{" +
			"font-size:13.5px;	" +
			"" +
			"}	" +
			"" +
			"		.titleText p{" +
			"margin-top:10px;		" +
			"font-size:13px;		" +
			"}	" +
			"" +
			"		/* Tablo Bölümü */" +
			"" +
			"		.tabloSection{" +
			"width:100%;" +
			"height:81%;" +
			"display:flex;" +
			"justify-content:center;" +
			"}	" +
			"" +
			"		.container{" +
			"width:100%;" +
			"height:auto;" +
             
            "margin-bottom:50px;" +
            "}	" +
			"" +
			"table{" +
			"text-align:center;	" +
			"border:1px solid black;	" +
			"" +
			"}	" +
			"" +
			"th{	" +
			"border:1px solid black;	" +
			"padding:2px;" +
			"}	" +
			"" +
			"td{	" +
			"border:1px solid black;	" +
			"padding:2px;" +
			"font-size:11px;		" +
			"font-weight:bold;	" +
			"padding-top:5px;		" +
			"padding-bottom:5px;	" +
			"		" +
			"" +
			"		}		" +
			"" +
			"		.lesson{" +
			"padding-right:88px;	" +
			"padding-left:88px;	" +
			"padding-top:5px;		" +
			"padding-bottom:5px;	" +
			"}	" +
			"		.history{" +
			"padding-right:40px;	" +
			"padding-left:40px;	" +
			"}	" +
			"		.time{	" +
			"padding-right:35px;	" +
			"padding-left:35px;	" +
			"}	" +
			"" +
			"		/* İsim Bölümü */" +
			"" +
            "		.lastSection{" +
            "width:900px;" +
            "height:7.5%;" +
            "display:flex;" +
            "justify-content:center;" +
            "}	" +
            "" +
            "		.container-name{" +

            "height:50px;" +
            "display:flex;" +
            "justify-content:flex-end;" +

                 "}	" +
            "" +
            "		.nameText{" +
            "font-size:13px;		" +
            "text-align:right;		" +
            "margin-right:10%;		" +


            "}	" +
            "		.myatay{" +
            "text-align:center;		" +


            "}	" +
            "" +
            "	</style>	" +
            "</head> 	";
            return yazı;
		}
		public string baslık(string DonemB, string SinavD)
		{
			string yazi = "<body>" +

			"<div class='main'>" +
			"	<div class='titleSection'>" +
			"		<div class='titleText'>" +
			"		  <h4>ABDURRAHMAN VE NERMİN BİLİMLİ MESLEKİ VE TEKNİK ANADOLU LİSESİ</h4>" +
			"		  <p>" + DonemB + " EĞİTİM ÖĞRETİM YILI<br>" +
			"		   " + SinavD.Split('.')[0] + ".DÖNEM " + SinavD.Split('.')[1] + ".ORTAK SINAV PROGRAMI<br>KOMİSYON</p>" +
			"	    </div>" +
			"	</div>";
			return yazi;

		}

		public string TablaB()
		{
			string yazi = "<center> <div class='tabloSection'> " +
					"<div class='container'>	 " +
                    "	<table>	 " +
					"		<tr> " +
					"		  <th> " +
					"SIRA " +
					"		  </th> " +
					" " +
					"		  <th colspan = '5' class='lesson'>	 " +
					"		  	DERS " +
					"		  </th> " +
					" " +
					"		  <th> " +
					"		  	SINIFLAR		 " +
					"		  </th> " +
					" " +
					"		  <th class='history'> " +
					"		  	TARİH " +
					"		  </th> " +
					" " +
					"		  <th colspan = '2' class='time'>	 " +
					"		  	SAAT " +
					"		  </th>  " +
					"<th colspan='2'>KOMİSYON ÜYESİ</th>" +
					"	    </tr> ";

			return yazi;
		}

		public string Tablo(string siralama, string ders, string Sınıf, string tarih, string saat,string Komisyon,string renk)
		{
			string yazi = "<tr>" +
					"<td bgcolor='"+ renk + "'>" + siralama + "</td>" +
					"<td colspan='5' bgcolor='" + renk + "'>" + ders + "</td>" +
					"<td bgcolor='" + renk + "'>" + Sınıf + "</td>" +
					"<td bgcolor='" + renk + "'>" + tarih + "</td>" +
					"<td bgcolor='" + renk + "'>" + saat.Split('|')[0] + "</td>" +
					"<td bgcolor='" + renk + "'>" + saat.Split('|')[1] + "</td>" +
					"<td colspan='2' bgcolor='" + renk + "'>" + Komisyon+"</td>"+
					"</tr>";
			return yazi;
		}

		public string son(string mudur)
		{ string okulMuduru= "Okul Müdürü  ";
			string yazi = "</table>" +
					"</div>" +
					"</div>" +
					"</center><div class='lastSection'><div class='container-name'><div class='nameText'><span class='myatay'>" + mudur  + "<br>"+okulMuduru+"</span></div></div></div>" +
					"</div>" +
					"</body>" +
					"</html>";
			return yazi;


		}

	}

	class OrtakSinavOgretmenGozetmen
	{
		public string ilk()
		{
			string pdf = "<!DOCTYPE html>																											  " +
						"<html>																													  " +
						"<head>																													  " +
						"	<meta charset = 'utf-8'>																								  " +
						" 																															  " +
						"	 <meta name = 'viewport' content = 'width=device-width, initial-scale=1'>												  " +
						"																															  " +
						"		<title> PDF </title>																							  " +
						"																															  " +
						"		<link rel = 'preconnect' href = 'https://fonts.googleapis.com'>													  " +
						"	   <link rel = 'preconnect' href = 'https://fonts.gstatic.com' crossorigin>											  " +
						"			<link href = 'https://fonts.googleapis.com/css2?family=Rubik&display=swap' rel = 'stylesheet'>				  " +
						"			   																												  " +
						"				   <style type = 'text/css'>																				  " +
						"					   *{																									  " +
						"			padding: 0;																										  " +
						"			margin: 0;																										  " +
						"				font-family: 'Rubik', sans-serif;																		  " +
						"			}																												  " +
						"																															  " +
						"			body {																											  " +
						"																						  " +
						"			color: var(--primary-text-color);																			  " +
						"				line-height: 1 %;																						  " +
						"			}																												  " +
						"																															  " +
						"		.main{																												  " +
						"			width: 800px;																									  " +
						"			height: 1200px;																									  " +
						"			background: #fff;																								  " +
						"			margin: 0 auto;																									  " +
						"																							  " +
						"		    display: block;																									  " +
						"			}																												  " +
						"																															  " +
						"		/* Başlık Bölümü */																									  " +
						"																															  " +
						"		.titleSection{																										  " +
						"			width: 100 %;																									  " +
						"			height: 11.5 %;																									  " +
						"			display: flex;																									  " +
						"				justify-content: center;																					  " +
						"				align-items: flex-end;																					  " +
						"			}																												  " +
						"																															  " +
						"		.titleText{																											  " +
						"				text-align: center;																						  " +
						"				flex-direction: column;																					  " +
						"			}																												  " +
						"																															  " +
						"		.titleText h4{																										  " +
						"				font-size: 13.5px;																						  " +
						"																															  " +
						"			}																												  " +
						"																															  " +
						"		.titleText p{																										  " +
						"				margin-top:10px;																							  " +
						"				font-size: 13px;																							  " +
						"			}																												  " +
						"																															  " +
						"		/* Tablo Bölümü */																									  " +
						"																															  " +
						"		.tabloSection{																										  " +
						"			width: 100 %;																									  " +
						"			height: 81 %;																									  " +
						"			display: flex;																									  " +
						"				justify-content: center;																					  " +
						"			}																												  " +
						"																															  " +
						"		.container{																											  " +
						"			width: 100 %;																									  " +
						"			height: auto;																									  " +
						"			}																												  " +
						"																															  " +
						"			table{																											  " +
						"				text-align: center;																						  " +
						"			border: 1px solid black;																						  " +
						"																															  " +
						"			}																												  " +
						"																															  " +
						"			th{																												  " +
						"			border: 1px solid black;																						  " +
						"			padding: 2px;																									  " +
						"			}																												  " +
						"																															  " +
						"			td{																												  " +
						"			border: 1px solid black;																						  " +
						"			padding: 2px;																									  " +
						"				font-size: 11px;																							  " +
						"				font-weight: bold;																						  " +
						"				padding-top: 5px;																							  " +
						"				padding-bottom: 5px;																						  " +
						"																						  " +
						"																															  " +
						"		}																													  " +
						"																															  " +
						"		.lesson{																											  " +
						"				padding-right:30px;																						  " +
						"				padding-left: 30px;																						  " +
						"				padding-top: 5px;																							  " +
						"				padding-bottom: 5px;																						  " +
						"			}																												  " +
						"		.history{																											  " +
						"				padding-right: 40px;																						  " +
						"				padding-left: 40px;																						  " +
						"			}																												  " +
						"		.time{																												  " +
						"				padding-right: 35px;																						  " +
						"				padding-left: 35px;																						  " +
						"			}																												  " +
						"																															  " +
						"		/* İsim Bölümü */																									  " +
						"																															  " +
                        "		.lastSection{" +
            "width:900px;" +
            "height:7.5%;" +
            "display:flex;" +
            "justify-content:center;" +
            "}	" +
            "" +
            "		.container-name{" +

            "height:50px;" +
            "display:flex;" +
            "justify-content:flex-end;" +

                 "}	" +
            "" +
            "		.nameText{" +
            "font-size:13px;		" +
            "text-align:right;		" +
            "margin-right:15%;		" +


            "}	" +
            "		.myatay{" +
            "text-align:center;		" +


            "}	" +
            "" +
            "	</style>	" +
            "</head> 	";
            return pdf;
		}

		public string baslık(string DonemB, string SinavD)
		{
			string yazi = "<body>" +

			"<div class='main'>" +
			"	<div class='titleSection'>" +
			"		<div class='titleText'>" +
			"		  <h4>ABDURRAHMAN VE NERMİN BİLİMLİ MESLEKİ VE TEKNİK ANADOLU LİSESİ</h4>" +
			"		  <p>" + DonemB + " EĞİTİM ÖĞRETİM YILI<br>" +
			"		   " + SinavD.Split('.')[0] + ".DÖNEM " + SinavD.Split('.')[1] + ".ORTAK SINAV PROGRAMI<br>GÖZETMEN</p>" +
			"	    </div>" +
			"	</div>";
			return yazi;

		}

		public string tabloB()
		{
			string pdf = "<br><br><br>"+
						"<center>"+
						"<div class='tabloSection'>				" +
						"<div class='container'>				  " +
						"	<table>								  " +
						"		<tr>							  " +
						"		  <th>							  " +
						"			SIRA						  " +
						"		  </th>							  " +
						"										  " +
						"		  <th colspan='5' class='lesson'> " +
						"		  	DERS						  " +
						"		  </th>							  " +
						"										  " +
						"		  <th>							  " +
						"		  	SINIFLAR					  " +
						"		  </th>							  " +
						"										  " +
						"		  <th class='history'>			  " +
						"		  	TARİH						  " +
						"		  </th>							  " +
						"										  " +
						"		  <th colspan='2' class='time'>	  " +
						"		  	SAAT						  " +
						"		  </th>							  " +
						"										  " +
						"		  <th class='owner'>			  " +
						"		  	GÖZETMEN					  " +
						"		  </th>							  " +
						"	    </tr>							  ";
			return pdf;
		}

		public string tabloilk(string siralama, string ders, string tarih, string saat, string komisyon, string gozetmen, string ilkgozetmen, string ilkSınıf,string renk)
		{

			string pdf = "<tr>								" +
						"  <td rowspan='" + gozetmen + "'  bgcolor='" + renk + "'>					" +
						"	" + siralama + "								" +
						"  </td>							" +
						"  <td colspan='5' rowspan='" + gozetmen + "'  bgcolor='" + renk + "'>		" +
						"  	" + ders + "						" +
						"  </td>							" +
						"									" +
						"  <td  bgcolor='" + renk + "'>" + ilkSınıf + "</td>						" +//ilk sınıf
						"  									" +
						"									" +
						"  <td rowspan='" + gozetmen + "'  bgcolor='" + renk + "'>					" +
						"  	" + tarih + "			" +
						"  </td>							" +
						"									" +
						"  <td rowspan='" + gozetmen + "'  bgcolor='" + renk + "'>					" +
						"  	" + saat.Split('|')[0] + "							" +
						"  </td>							" +
						"  <td rowspan='" + gozetmen + "'  bgcolor='" + renk + "'>					" +
						"  	" + saat.Split('|')[1] + "							" +
						"  </td>							" +
						"  									" +
						"  <td  bgcolor='" + renk + "'>" + ilkgozetmen + "</td>						" +//ilk öğretmen
						"									" +
						"									" +
						"</tr>								";

			return pdf;
		}

		public string tabloSon(string ogretmen, string sınıf,string renk)
		{
			string pdf = "<tr>				 " +
						"<td  bgcolor='" + renk + "'>" + sınıf + "</td>	 " +
						"<td  bgcolor='" + renk + "'>" + ogretmen + "</td>		 " +
						"</tr>				 ";

			return pdf;

		}

		public string son(string mudur)
		{
            string yazi = "</table>" +
                "</div>" +
                "</div>" +
                "</center><div class='lastSection'><div class='container-name'><div class='nameText'><br><br><span  class='myatay' >" + mudur + "<br>Okul Müdürü</span></div></div></div>" +
                "</div>" +
                "</body>" +
                "</html>";
            return yazi;


        }

	}

	class OrtakSinavOgretmen
    {
		public string ilk()
        {
			string pdf= "<!DOCTYPE html>																											  "+
						"<html>																													  "+
						"<head>																													  "+
						"	<meta charset = 'utf-8'>																								  "+
						" 																															  "+
						"	 <meta name = 'viewport' content = 'width=device-width, initial-scale=1'>												  "+
						"																															  "+
						"		<title> PDF </title>																							  "+
						"																															  "+
						"		<link rel = 'preconnect' href = 'https://fonts.googleapis.com'>													  "+
						"	   <link rel = 'preconnect' href = 'https://fonts.gstatic.com' crossorigin>											  "+
						"			<link href = 'https://fonts.googleapis.com/css2?family=Rubik&display=swap' rel = 'stylesheet'>				  "+
						"			   																												  "+
						"				   <style type = 'text/css'>																				  "+
						"					   *{																									  "+
						"			padding: 0;																										  "+
						"			margin: 0;																										  "+
						"				font-family: 'Rubik', sans-serif;																		  "+
						"			}																												  "+
						"																															  "+
						"			body {																											  "+
						"																						  "+
						"			color: var(--primary-text-color);																			  "+
						"				line-height: 154 %;																						  "+
						"			}																												  "+
						"																															  "+
						"		.main{																												  "+
						"			width: 800px;																									  "+
						"			height: 1200px;																									  "+
						"			background: #fff;																								  "+
						"			margin: 0 auto;																									  "+
						"																							  "+
						"		    display: block;																									  "+
						"			}																												  "+
						"																															  "+
						"		/* Başlık Bölümü */																									  "+
						"																															  "+
						"		.titleSection{																										  "+
						"			width: 100 %;																									  "+
						"			height: 11.5 %;																									  "+
						"			display: flex;																									  "+
						"				justify-content: center;																					  "+
						"				align-items: flex-end;																					  "+
						"			}																												  "+
						"																															  "+
						"		.titleText{																											  "+
						"				text-align: center;																						  "+
						"				flex-direction: column;																					  "+
						"			}																												  "+
						"																															  "+
						"		.titleText h4{																										  "+
						"				font-size: 13.5px;																						  "+
						"																															  "+
						"			}																												  "+
						"																															  "+
						"		.titleText p{																										  "+
						"				margin-top:10px;																							  "+
						"				font-size: 13px;																							  "+
						"			}																												  "+
						"																															  "+
						"		/* Tablo Bölümü */																									  "+
						"																															  "+
						"		.tabloSection{																										  "+
						"			width: 100 %;																									  "+
						"			height: 81 %;																									  "+
						"			display: flex;																									  "+
						"				justify-content: center;																					  "+
						"			}																												  "+
						"																															  "+
						"		.container{																											  "+
						"			width: 100 %;																									  "+
						"			height:auto;																									  "+
						"			}																												  "+
						"																															  "+
						"			table{																											  "+
						"				text-align: center;																						  "+
						"			border: 1px solid black;																						  "+
						"																															  "+
						"			}																												  "+
						"																															  "+
						"			th{																												  "+
						"			border: 1px solid black;																						  "+
						"			padding: 2px;																									  "+
						"			}																												  "+
						"																															  "+
						"			td{																												  "+
						"			border: 1px solid black;																						  "+
						"			padding: 2px;																									  "+
						"				font-size: 11px;																							  "+
						"				font-weight: bold;																						  "+
						"				padding-top: 5px;																							  "+
						"				padding-bottom: 5px;																						  "+
						"			background: #CCCCCC	;																							  "+
						"																															  "+
						"		}																													  "+
						"																															  "+
						"		.lesson{																											  "+
						"				padding-right:30px;																						  "+
						"				padding-left: 30px;																						  "+
						"				padding-top: 5px;																							  "+
						"				padding-bottom: 5px;																						  "+
						"			}																												  "+
						"		.history{																											  "+
						"				padding-right: 40px;																						  "+
						"				padding-left: 40px;																						  "+
						"			}																												  "+
						"		.time{																												  "+
						"				padding-right: 35px;																						  "+
						"				padding-left: 35px;																						  "+
						"			}																												  "+
						"																															  "+
						"		/* İsim Bölümü */																									  "+
						"																															  "+
						"		.lastSection{																										  "+
						"			width:100%;																									  "+
						"			height: 7.5%;																									  "+
						"			display: flex;																									  "+
						"			justify-content: center;																			  "+
						"			}																												  "+
						"																															  "+
						"		.container-name{																									  "+
						"			width: 70 %;																									  "+
						"			height: 50px;																									  "+
					
                         
                        "																							  " +
						"			}																												  "+
						"																															  "+
						"		.nameText{																											  "+
						"				font-size: 13px;																							  "+
                        "			padding-rigth: 50px;																									  " +
                        "			}																												  " +
                       
                        "																															  " +
						"	</style>																												  "+
						"</head> 																												  ";
			return pdf;
        }

		public string baslık(string DonemB, string SinavD)
		{
			string yazi = "<body>" +

			"<div class='main'>" +
			"	<div class='titleSection'>" +
			"		<div class='titleText'>" +
			"		  <h4>ABDURRAHMAN VE NERMİN BİLİMLİ MESLEKİ VE TEKNİK ANADOLU LİSESİ</h4>" +
			"		  <p>" + DonemB + " EĞİTİM ÖĞRETİM YILI<br>" +
			"		   " + SinavD.Split('.')[0] + ".DÖNEM " + SinavD.Split('.')[1] + ".ORTAK SINAV PROGRAMI</p>" +
			"	    </div>" +
			"	</div>";
			return yazi;

		}

		public string tabloB()
        {
			string pdf = "<div class='tabloSection'>				" +
						"<div class='container'>				  " +
						"	<table>								  " +
						"		<tr>							  " +
						"		  <th>							  " +
						"			SIRA						  " +
						"		  </th>							  " +
						"										  " +
						"		  <th colspan='5' class='lesson'> " +
						"		  	DERS						  " +
						"		  </th>							  " +
						"										  " +
						"		  <th>							  " +
						"		  	SINIFLAR					  " +
						"		  </th>							  " +
						"										  " +
						"		  <th class='history'>			  " +
						"		  	TARİH						  " +
						"		  </th>							  " +
						"										  " +
						"		  <th colspan='2' class='time'>	  " +
						"		  	SAAT						  " +
						"		  </th>							  " +
						"										  " +
						"		  <th class='owner'>			  " +
						"		  	GÖZETMEN					  " +
						"		  </th>							  " +
						"		  <th>							  " +
						"		  	KOMİSYON ÜYESİ				  " +
						"		  </th>							  " +
						"	    </tr>							  ";
			return pdf;
        }

		public string tabloilk(string siralama, string ders,  string tarih, string saat , string komisyon,string gozetmen,string ilkgozetmen,string ilkSınıf)
        {
			
			string pdf = "<tr>								" +
						"  <td rowspan='"+ gozetmen + "'>					" +
						"	"+ siralama + "								" +
						"  </td>							" +
						"  <td colspan='5' rowspan='" + gozetmen + "'>		" +
						"  	"+ ders + "						" +
						"  </td>							" +
						"									" +
						"  <td>"+ ilkSınıf + "</td>						" +//ilk sınıf
						"  									" +
						"									" +
						"  <td rowspan='" + gozetmen + "'>					" +
						"  	"+ tarih + "			" +
						"  </td>							" +
						"									" +
						"  <td rowspan='" + gozetmen + "'>					" +
						"  	"+ saat.Split('|')[0] + "							" +
						"  </td>							" +
						"  <td rowspan='" + gozetmen + "'>					" +
						"  	"+ saat.Split('|')[1] + "							" +
						"  </td>							" +
						"  									" +
						"  <td>"+ ilkgozetmen + "</td>						" +//ilk öğretmen
						"									" +
						"  <td rowspan='" + gozetmen + "'>					" +
						"  	"+ komisyon + "				" +//Komisyon
						"  </td>							" +
						"									" +
						"</tr>								";

			return pdf;
        }

		public string tabloSon(string ogretmen, string sınıf)
        {
			string pdf = "<tr>				 " +
						"<td>"+ sınıf + "</td>	 " +
						"<td>"+ ogretmen + "</td>		 " +
						"</tr>				 ";

			return pdf;

		}

		public string son(string mudur)
		{
			string yazi = "</table>" +
					"</div>" +
					"</div>" +
					"</center>"+
                    "<div class='lastSection'><div class='container-name'><div class='nameText'><p>" + mudur + "<br>Okul Müdürü</p></div></div></div>" +
					"</div>" +
					"</body>" +
					"</html>";
			return yazi;


		}

	}

}
