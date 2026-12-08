<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ErrorPage.aspx.cs" Inherits="ErrorPage" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link rel="stylesheet" href=" https://cdnjs.cloudflare.com/ajax/libs/twitter-bootstrap/4.4.1/css/bootstrap.min.css" integrity="sha384-Vkoo8x4CGsO3+Hhxv8T/Q5PaXtkKtu6ug5TOeNV6gBiFeWPGFN9MuhOf23Q9Ifjh" crossorigin="anonymous"/>
    <link rel="stylesheet" href=" https://cdnjs.cloudflare.com/ajax/libs/font-awesome/5.13.0/css/all.min.css" integrity="sha384-Bfad6CLCknfcloXFOyFnlgtENryhrpZCe29RTifKEixXQZ38WheV+i/6YWSzkz3V" crossorigin="anonymous"/>
    <link rel="stylesheet" href=" https://cdnjs.cloudflare.com/ajax/libs/animate.css/3.7.2/animate.min.css" integrity="sha384-7/Tl0k65OTvDSvtuq7aPR7aa0aCz7ZKqHsbMRLxhzueldW+9MZpCe9LB1c5UBuNS" crossorigin="anonymous"/>
   
<style>#mainCard{
  min-height:100vh;
  align-items:center;
}
@import url('https://fonts.googleapis.com/css2?family=Staatliches&display=swap');

.font-staatliches {
  font-family: 'Staatliches', cursive;
}
h4 {
  font-family: "sans-sarif";
  font-weight:bold;
}</style>
    <link rel="stylesheet" href="resources/css/auction-portal.css?v=4" media="screen" />
</head>
<body class="auction-standalone">
    <form id="form1" runat="server" method="post">
        <main class="container">
  <div class="row" id="mainCard">
    <section class="col-md-6 offset-md-3">
      
      <div class="card text-center animated zoomIn slow p-5 shadow-lg">
        
         <span><i class="far text-warning fa-5x fa-frown"></i></span>
        
        <p class="display-3 mt-2 font-staatliches">Oops!</p>
        
       
        
        <h2 class="text-danger mb-3 font-weight-bold font-staatliches"> We apologize for the inconvenience. Please try again later.</h2>
          <p>Error details: <label runat="server" id="errlb"></label></p>
          <p><a class="btn btn-primary btn-block rounded-pill" href="Default.aspx">Return to Home</a></p>
        
        
      </div>
    </section>
  </div>
</main>
        
    </form>
</body>
</html>




