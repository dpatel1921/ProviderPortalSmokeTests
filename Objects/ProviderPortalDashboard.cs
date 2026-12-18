using OpenQA.Selenium;
using SeleniumExtras.PageObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProviderPortalSmokeTest.Objects
{
    internal class ProviderPortalDashboard
    {
        private IWebDriver driver;
        [FindsBy(How = How.XPath, Using = "//INPUT[@id='Email']")]
        public IWebElement ProviderName { get; set; }
        [FindsBy(How = How.XPath, Using = "//INPUT[@id='providerpasswordField']")]
        public IWebElement ProviderPassword { get; set; }
        [FindsBy(How = How.CssSelector, Using = ".rz-button-box")]
        public IWebElement LoginButton { get; set; }
        [FindsBy(How = How.XPath, Using = "//BUTTON[@class='btn btn-primary']")]
        public IWebElement Login { get; set; }
        [FindsBy(How = How.XPath, Using = "//LABEL[@class='form-check-label'][text()=' Security question']")]
        public IWebElement RadioSelect { get; set; }
        [FindsBy(How = How.XPath, Using = "//INPUT[@id='securityAnswer']")]
        public IWebElement SecurityAnswer { get; set; }
        [FindsBy(How = How.XPath, Using = "//BUTTON[@id='btSendCode']")]
        public IWebElement SecurityLogin { get; set; }
        [FindsBy(How = How.CssSelector, Using = "button#btnLoginSecurityQestion")]
        public IWebElement Button { get; set; }
        [FindsBy(How = How.XPath, Using = "/html/body/form/div[3]/div[1]/div[1]/div/div/fieldset/p[6]/b/a")]
        public IWebElement Placeholder { get; set; }
        [FindsBy(How = How.XPath, Using = "//SPAN[@class='rz-link-text'][contains (text(),'Cases Pending Acceptance')]")]
        public IWebElement Pendingcases { get; set; }
        [FindsBy(How = How.XPath, Using = "//SPAN[@class='rz-navigation-item-text'][text()='Service/Event Search']")]
        public IWebElement ServiceEvent { get; set; }
        [FindsBy(How = How.XPath, Using = "//span[normalize-space()='Cases Awaiting First Appointment Confirmation']")]
        public IWebElement AptConfirm { get; set; }
        [FindsBy(How = How.XPath, Using = "//SPAN[@class='rz-button-text'][text()='Confirm 1st Appt. Date']")]
        public IWebElement AptConfirm1 { get; set; }
        [FindsBy(How = How.XPath, Using = "//SPAN[@class='rz-button-text'][text()='Save']")]
        public IWebElement AptConfirm2 { get; set; }
        [FindsBy(How = How.XPath, Using = "//span[normalize-space()='Update Contact Info']")]
        public IWebElement UpdateContactInfo { get; set; }
        [FindsBy(How = How.XPath, Using = "//span[normalize-space()='View My Invoice']")]
        public IWebElement ViewInvoice { get; set; }
        [FindsBy(How = How.XPath, Using = "//span[normalize-space()='Documents - Information']")]
        public IWebElement ViewDoc { get; set; }
        [FindsBy(How = How.XPath, Using = "//span[normalize-space()='Releasing Client Information']")]
        public IWebElement ViewDoc1 { get; set; }
        [FindsBy(How = How.XPath, Using = "//span[normalize-space(text())='Touchpoint']")]
        public IWebElement ViewDoc2 { get; set; }
        [FindsBy(How = How.XPath, Using = "//span[normalize-space(text())='General Resources & Training Opportunities']")]
        public IWebElement ViewDoc3 { get; set; }
        [FindsBy(How = How.XPath, Using = "//span[normalize-space(text())='Counselling Services']")]
        public IWebElement ViewDoc4 { get; set; }
        [FindsBy(How = How.XPath, Using = "//span[normalize-space(text())='Enhanced Mental Health Care']")]
        public IWebElement ViewDoc5 { get; set; }
        [FindsBy(How = How.XPath, Using = "//span[normalize-space(text())='Crisis Management Services']")]
        public IWebElement ViewDoc6 { get; set; }
        [FindsBy(How = How.XPath, Using = "//span[normalize-space(text())='LifeSmart']")]
        public IWebElement ViewDoc7 { get; set; }
        [FindsBy(How = How.XPath, Using = "//span[normalize-space(text())='Health Promotions']")]
        public IWebElement ViewDoc8 { get; set; }
        [FindsBy(How = How.XPath, Using = "//span[normalize-space(text())='Workplace Interventions']")]
        public IWebElement ViewDoc9 { get; set; }
        [FindsBy(How = How.XPath, Using = "//span[normalize-space(text())='Complex Care & Specialty Services']")]
        public IWebElement ViewDoc10 { get; set; }
        [FindsBy(How = How.XPath, Using = "//span[@class='rz-navigation-item-text'][normalize-space()='Support Links']")]
        public IWebElement Support0 { get; set; }
        [FindsBy(How = How.XPath, Using = "//a[@title='Regional Offices']")]
        public IWebElement Support1 { get; set; }
        [FindsBy(How = How.XPath, Using = "//a[@title='Touchpoint']")]
        public IWebElement Support2 { get; set; }
        [FindsBy(How = How.XPath, Using = "//a[@title='Support']")]
        public IWebElement Support3 { get; set; }
        [FindsBy(How = How.XPath, Using = "//span[@class='rz-tabview-title']")]
        public IWebElement Support4 { get; set; }
        [FindsBy(How = How.XPath, Using = "//span[normalize-space()='Message Centre Archive']")]
        public IWebElement MessageCentre { get; set; }
        [FindsBy(How = How.XPath, Using = "(//span[@class='rz-cell-data rz-text-truncate']//a)[1]")]
        public IWebElement MessageCentre1 { get; set; }
        [FindsBy(How = How.XPath, Using = "//SPAN[@class='rz-button-text'][text()='Close']")]
        public IWebElement MessageCentre2 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//SPAN[@class='rz-button-text'][text()='Delete'])[1]")]
        public IWebElement MessageCentre3 { get; set; }
        [FindsBy(How = How.XPath, Using = "//SPAN[@class='rz-button-text'][text()='Add New']")]
        public IWebElement Addnewcontact { get; set; }
        [FindsBy(How = How.XPath, Using = "//div[@class='rz-dropdown rz-state-empty']")]
        public IWebElement ViewInvoice1 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//li[@class='rz-dropdown-item ']//span)[2]")]
        public IWebElement ViewInvoice2 { get; set; }
        [FindsBy(How = How.XPath, Using = "//SPAN[@class='rz-button-box']")]
        public IWebElement ViewInvoice3 { get; set; }
        [FindsBy(How = How.XPath, Using = "//span[contains(@class,'notranslate rzi rzi-times')]")]
        public IWebElement ViewInvoice4 { get; set; }
        [FindsBy(How = How.XPath, Using = "//div[@class='rz-dropdown valid']")]
        public IWebElement Addnewcontactselect { get; set; }
        [FindsBy(How = How.XPath, Using = "//li[contains(@aria-label,'Home_Phone')]//span[1]")]
        public IWebElement Addnewcontactphone { get; set; }
        [FindsBy(How = How.XPath, Using = "//INPUT[@id='DisplayValue']")]
        public IWebElement Addnewcontactvalue { get; set; }
        [FindsBy(How = How.XPath, Using = "(//LABEL[@class='rz-chkbox-label'])[1]")]
        public IWebElement Addnewcontactcheckbox { get; set; }
        [FindsBy(How = How.XPath, Using = "//i[normalize-space()='check']")]
        public IWebElement Addnewcontactsave { get; set; }
        [FindsBy(How = How.XPath, Using = "(//button[@type='button'])[2]")]
        public IWebElement Addnewcontactedit { get; set; }
        [FindsBy(How = How.XPath, Using = "(//button[@type='button'])[3]")]
        public IWebElement Addnewcontactdelete { get; set; }
        [FindsBy(How = How.XPath, Using = "//SPAN[@class='rz-button-text'][text()='Close']")]
        public IWebElement Close { get; set; }
        [FindsBy(How = How.XPath, Using = "//SPAN[@class='rz-link-text'][contains (text(),'Cases Awaiting First Appointment Confirmation ')]")]
        public IWebElement Casesawaiting { get; set; }
        [FindsBy(How = How.XPath, Using = "//SPAN[@class='rz-link-text'][contains (text(),'Request for Case Extension')]")]
        public IWebElement Requestcaseext { get; set; }
        [FindsBy(How = How.XPath, Using = "//SPAN[@class='rz-link-text'][contains (text(),'Pending(Draft)')]")]
        public IWebElement PendingDraft { get; set; }
        [FindsBy(How = How.XPath, Using = "//SPAN[@class='rz-link-text'][contains (text(),'My open cases')]")]
        public IWebElement OpenCases { get; set; }
        [FindsBy(How = How.XPath, Using = "//span[normalize-space(text())='Open Cases with either e-counselling or general unread messages: (0)']")]
        public IWebElement Ecounseling { get; set; }
        [FindsBy(How = How.XPath, Using = "//SPAN[@class='rz-navigation-item-text'][text()='Schedules']")]
        public IWebElement Schedules { get; set; }
        [FindsBy(How = How.XPath, Using = "//SPAN[@class='rz-navigation-item-text'][text()='My Calendar']")]
        public IWebElement Calendar { get; set; }
        [FindsBy(How = How.XPath, Using = "(//SPAN[@class='rz-navigation-item-text'][text()='My open cases'])[2]")]
        public IWebElement Myopencases { get; set; }
        [FindsBy(How = How.XPath, Using = "//SPAN[@class='rz-navigation-item-text'][text()='Update Contact Info']")]
        public IWebElement Contactinfo { get; set; }
        [FindsBy(How = How.XPath, Using = "//SPAN[@class='rz-navigation-item-text'][contains (text(), 'Message Board')]")]
        public IWebElement Messages { get; set; }
        [FindsBy(How = How.XPath, Using = "//SPAN[@class='rz-navigation-item-text'][text()='View My Profile']")]
        public IWebElement Profile { get; set; }
        [FindsBy(How = How.XPath, Using = "//SPAN[@class='rz-navigation-item-text'][text()='Documents - Information']")]
        public IWebElement Documents { get; set; }
        [FindsBy(How = How.XPath, Using = "//SPAN[@class='rz-navigation-item-text'][text()='View My Invoice']")]
        public IWebElement Invoice { get; set; }
        [FindsBy(How = How.XPath, Using = "//SPAN[@class='rz-navigation-item-text'][text()='Support Links']")]
        public IWebElement Support { get; set; }
        [FindsBy(How = How.XPath, Using = "//SPAN[@class='rz-navigation-item-text'][text()='Message Centre Archive']")]
        public IWebElement Archive { get; set; }
        [FindsBy(How = How.XPath, Using = "//BUTTON[@class='btn btn-nav-item btn-nav-search btn-icon-spaced'][text()='Log out']")]
        public IWebElement Logout { get; set; }
        [FindsBy(How = How.XPath, Using = "//input[@placeholder='Case ID']")]
        public IWebElement Servicesearch { get; set; }
        [FindsBy(How = How.XPath, Using = "(//SPAN[@class='rz-button-box'])[1]")]
        public IWebElement Searchclick { get; set; }
        [FindsBy(How = How.XPath, Using = "(//SPAN[@class='rz-button-box'])[3]")]
        public IWebElement OpenCase { get; set; }
        [FindsBy(How = How.XPath, Using = "//SPAN[@class='rz-dropdown-label rz-inputtext rz-placeholder']")]
        public IWebElement AddForm { get; set; }
        [FindsBy(How = How.XPath, Using = "//A[@href=''][text()='Go to Calendar']")]
        public IWebElement Aptbooking { get; set; }
        [FindsBy(How = How.XPath, Using = "(//SPAN[@class='rz-button-text'][text()='Book'])[1]")]
        public IWebElement Aptbooking1 { get; set; }
        [FindsBy(How = How.XPath, Using = "//div[contains(@class,'rz-dropdown valid')]")]
        public IWebElement Aptbooking2 { get; set; }
        [FindsBy(How = How.XPath, Using = "//span[normalize-space()='phone']")]
        public IWebElement Aptbooking3 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//SPAN[@class='rz-radiobutton-label'])[3]")]
        public IWebElement Aptbooking4 { get; set; }
        [FindsBy(How = How.XPath, Using = "//button[@type='submit']")]
        public IWebElement Aptbooking5 { get; set; }
        [FindsBy(How = How.XPath, Using = "//SPAN[@class='rz-button-text'][text()='DETAILS Confirmed with Client']")]
        public IWebElement Aptbooking6 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//button[@type='button'])[2]")]
        public IWebElement Profile1 { get; set; }
        [FindsBy(How = How.XPath, Using = "//SPAN[@class='rz-tabview-title'][text()='Contact Device']")]
        public IWebElement Profile2 { get; set; }
        [FindsBy(How = How.XPath, Using = "//SPAN[@class='rz-tabview-title'][text()='Address']")]
        public IWebElement Profile3 { get; set; }
        [FindsBy(How = How.XPath, Using = "//SPAN[@class='rz-button-text'][text()='Close']")]
        public IWebElement Profile4 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//div[contains(@class,'rz-dropdown rz-state-empty')])[2]")]
        public IWebElement Filter { get; set; }
        [FindsBy(How = How.XPath, Using = "//li[contains(.,'Monday')]")]
        public IWebElement Filter1 { get; set; }
        [FindsBy(How = How.XPath, Using = "//SPAN[@class='rz-button-text'][text()='Apply Filter']")]
        public IWebElement Filter2 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//SPAN[@class='rz-button-text'][text()='Hold Appt'])[1]")]
        public IWebElement Hold { get; set; }
        [FindsBy(How = How.XPath, Using = "//SPAN[@class='rz-button-text'][text()='Hold']")]
        public IWebElement Hold1 { get; set; }
        [FindsBy(How = How.XPath, Using = "//SPAN[@class='rz-button-text'][text()='Release']")]
        public IWebElement Hold2 { get; set; }
        [FindsBy(How = How.XPath, Using = "//span[normalize-space()='Rebook Or Cancel Appointment']")]
        public IWebElement Rebooking { get; set; }
        [FindsBy(How = How.XPath, Using = "//span[normalize-space(text())='Cancel']")]
        public IWebElement Rebooking1 { get; set; }
        [FindsBy(How = How.XPath, Using = "//SPAN[@class='rz-button-text'][text()='Cancel Appointment']")]
        public IWebElement Rebooking2 { get; set; }
        [FindsBy(How = How.XPath, Using = "//div[contains(@class,'rz-dropdown valid')]")]
        public IWebElement Rebooking5 { get; set; }
        [FindsBy(How = How.XPath, Using = "//span[normalize-space(text())='Legitimate Cancellation']")]
        public IWebElement Rebooking6 { get; set; }
        [FindsBy(How = How.XPath, Using = "//span[normalize-space(text())='Resend email/sms']")]
        public IWebElement Rebooking3 { get; set; }
        [FindsBy(How = How.XPath, Using = "//SPAN[@class='rz-button-text'][text()='Send Email']")]
        public IWebElement Rebooking4 { get; set; }
        [FindsBy(How = How.XPath, Using = "//SPAN[@class='rz-button-text'][text()='Add Document']")]
        public IWebElement AddDocument { get; set; }
        [FindsBy(How = How.XPath, Using = "(//label[normalize-space(text())='Notes']/following::input)[2]")]
        public IWebElement FiletoUpload { get; set; }
        [FindsBy(How = How.XPath, Using = "//span[normalize-space(text())='Save']")]
        public IWebElement SaveFile { get; set; }
        [FindsBy(How = How.XPath, Using = "//li[@aria-label='EMHC First Session Note & Billing form']//span[1]")]
        public IWebElement EMHC { get; set; }
        [FindsBy(How = How.XPath, Using = "//SPAN[@class='rz-button-text'][text()='Add Event']")]
        public IWebElement AddEMHC { get; set; }
        [FindsBy(How = How.XPath, Using = "(//SPAN[@aria-hidden='true'])[1]")]
        public IWebElement Datetime { get; set; }
        [FindsBy(How = How.XPath, Using = "(//div[contains(@class,'rz-dropdown valid')])[4]")]
        public IWebElement Selectoffice { get; set; }
        [FindsBy(How = How.XPath, Using = "//INPUT[@id='dpSessionDate']")]
        public IWebElement SendDate { get; set; }
        [FindsBy(How = How.XPath, Using = "(//I[@class='rz-button-icon-left rzi'])[15]")]
        public IWebElement SendTime { get; set; }
        [FindsBy(How = How.XPath, Using = "(//I[@class='rz-button-icon-left rzi'])[17]")]
        public IWebElement SendTimeEMHC { get; set; }
        [FindsBy(How = How.XPath, Using = "//i[normalize-space()='schedule']")]
        public IWebElement SendTimeCouns { get; set; }
        [FindsBy(How = How.XPath, Using = "//A[@class='link'][text()='16:00']")]
        public IWebElement SelectTime { get; set; }
        [FindsBy(How = How.XPath, Using = "(//SPAN)[734]")]
        public IWebElement Office { get; set; }
        [FindsBy(How = How.XPath, Using = "//span[text()='[EMHC - Scheduled DC/TC Only(English Only)] 47A8BD6- wEST 1234 - 108 Mile RanchLocation Nickname^Anxiety & Depression Cases | 55.00CAD PerHour']")]
        public IWebElement COffice { get; set; }
        [FindsBy(How = How.XPath, Using = "(//SPAN)[721]")]
        public IWebElement SubEMHCOffice { get; set; }
        [FindsBy(How = How.XPath, Using = "//span[normalize-space(text())='[HH Regina] 2400 College Ave - Unit 101 - ReginaLocation Nickname^Anxiety & Depression Cases | 55.00CAD PerHour']")]
        public IWebElement OAATOffice { get; set; }
        [FindsBy(How = How.XPath, Using = "//span[normalize-space(text())='N/A']")]
        public IWebElement Minorconsent { get; set; }
        [FindsBy(How = How.XPath, Using = "(//SPAN[@class='rz-dropdown-label rz-inputtext rz-placeholder'])[1]")]
        public IWebElement Majorissue { get; set; }
        [FindsBy(How = How.XPath, Using = "//span[normalize-space(text())='Alcohol']")]
        public IWebElement Majorissueselect { get; set; }
        [FindsBy(How = How.XPath, Using = "//label[normalize-space(text())='Aggressive Behaviour']")]
        public IWebElement Currentrisks1 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//span[contains(@class,'rz-dropdown-label rz-inputtext')])[11]")]
        public IWebElement Levelrisk1 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//SPAN[@class='rz-dropdown-trigger-icon  rzi rzi-chevron-down'])[9]")]
        public IWebElement Levelrisk2 { get; set; }
        [FindsBy(How = How.XPath, Using = "//span[text()='Moderate']")]
        public IWebElement Levelrisk1select { get; set; }
        [FindsBy(How = How.XPath, Using = "(//SPAN[@class='rz-dropdown-label rz-inputtext rz-placeholder'])[1]")]
        public IWebElement Attendance { get; set; }
        [FindsBy(How = How.XPath, Using = "(//SPAN[@class='rz-dropdown-trigger-icon  rzi rzi-chevron-down'])[6]")]
        public IWebElement CAttendance { get; set; }
        [FindsBy(How = How.XPath, Using = "//span[text()='Attended']")]
        public IWebElement AttendanceStatus { get; set; }
        [FindsBy(How = How.XPath, Using = "(//SPAN[@class='rz-dropdown-label rz-inputtext rz-placeholder'])[1]")]
        public IWebElement DeliveryMethod { get; set; }
        [FindsBy(How = How.XPath, Using = "//span[text()='In Person']")]
        public IWebElement DeliveryMethodType { get; set; }
        [FindsBy(How = How.XPath, Using = "(//div[@class='rz-radiobutton-box'])[2]")]
        public IWebElement Consent { get; set; }
        [FindsBy(How = How.XPath, Using = "(//DIV[@class='rz-chkbox-box'])[3]")]
        public IWebElement Primaryissue { get; set; }
        [FindsBy(How = How.XPath, Using = "(//DIV[@class='rz-chkbox-box'])[5]")]
        public IWebElement Secondaryissue { get; set; }
        [FindsBy(How = How.XPath, Using = "(//label[normalize-space(text())='Sleep Patterns:']/following::textarea)[1]")]
        public IWebElement FuncAssessment { get; set; }
        [FindsBy(How = How.XPath, Using = "(//label[normalize-space(text())='Appetite:']/following::textarea)[1]")]
        public IWebElement FuncAssessment1 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//label[normalize-space(text())='Current Mood:']/following::textarea)[1]")]
        public IWebElement FuncAssessment2 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//label[normalize-space(text())='Memory/Concentration:']/following::textarea)[1]")]
        public IWebElement FuncAssessment3 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//label[normalize-space(text())='Medical Problems/Concerns:']/following::textarea)[1]")]
        public IWebElement FuncAssessment4 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//SPAN[@class='rz-radiobutton-label'])[5]")]
        public IWebElement Measuring { get; set; }
        [FindsBy(How = How.XPath, Using = "(//SPAN[@class='rz-radiobutton-label'])[3]")]
        public IWebElement Measuringsub { get; set; }
        [FindsBy(How = How.XPath, Using = "(//SPAN[@class='rz-radiobutton-label'])[7]")]
        public IWebElement Measuringprinciples { get; set; }
        [FindsBy(How = How.XPath, Using = "(//SPAN[@class='rz-radiobutton-label'])[9]")]
        public IWebElement Measuringreview { get; set; }
        [FindsBy(How = How.XPath, Using = "(//LABEL[@class='rz-chkbox-label'])[10]")]
        public IWebElement Substance { get; set; }
        [FindsBy(How = How.XPath, Using = "(//SPAN[@class='rz-radiobutton-label'])[12]")]
        public IWebElement Substanceuse { get; set; }
        [FindsBy(How = How.XPath, Using = "(//SPAN[@class='rz-radiobutton-label'])[15]")]
        public IWebElement SubstanceuseComplete { get; set; }
        [FindsBy(How = How.XPath, Using = "(//SPAN[@class='rz-radiobutton-label'])[17]")]
        public IWebElement SubstanceuseComplete1 { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='1733']")]
        public IWebElement Textarea1 { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='1775']")]
        public IWebElement Textareasession { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='1932']")]
        public IWebElement CCRStext { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='1958']")]
        public IWebElement Subgoal { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='1959']")]
        public IWebElement Subgoal1 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//SPAN[@class='rz-radiobutton-label'])[21]")]
        public IWebElement CCRSsuicide { get; set; }
        [FindsBy(How = How.XPath, Using = "(//LABEL[@class='rz-chkbox-label'])[18]")]
        public IWebElement Otherrisk { get; set; }
        [FindsBy(How = How.XPath, Using = "(//SPAN[@class='rz-radiobutton-label'])[26]")]
        public IWebElement Clientsafety { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='1734']")]
        public IWebElement Disability { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='1734']")]
        public IWebElement Textarea2 { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='1948']")]
        public IWebElement Textarearelevant { get; set; }
        [FindsBy(How = How.XPath, Using = "(//SPAN[@class='rz-radiobutton-label'])[28]")]
        public IWebElement Disabilityform { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='106']")]
        public IWebElement Textarea3 { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='107']")]
        public IWebElement Textarea4 { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='96']")]
        public IWebElement Textarea5 { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='98']")]
        public IWebElement Textarea6 { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='104']")]
        public IWebElement Textarea7 { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='103']")]
        public IWebElement Textarea8 { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='1736']")]
        public IWebElement Textarea9 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//DIV[@class='rz-chkbox-box'])[10]")]
        public IWebElement PMHD { get; set; }
        [FindsBy(How = How.XPath, Using = "(//DIV[@class='rz-chkbox-box'])[11]")]
        public IWebElement Touchpoint { get; set; }
        [FindsBy(How = How.XPath, Using = "(//LABEL[@class='rz-chkbox-label'])[18]")]
        public IWebElement MBC { get; set; }
        [FindsBy(How = How.XPath, Using = "(//LABEL[@class='rz-chkbox-label'])[20]")]
        public IWebElement CompletedMeasures { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='1942']")]
        public IWebElement Textarea10 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//LABEL[@class='rz-chkbox-label'])[22]")]
        public IWebElement PHQ9 { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='1943']")]
        public IWebElement Textarea11 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//LABEL[@class='rz-chkbox-label'])[25]")]
        public IWebElement GAD { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='1317']")]
        public IWebElement Textarea12 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//LABEL[@class='rz-chkbox-label'])[28]")]
        public IWebElement PCL { get; set; }
        [FindsBy(How = How.XPath, Using = "(//LABEL[@class='rz-chkbox-label'])[38]")]
        public IWebElement SUBS { get; set; }
        [FindsBy(How = How.XPath, Using = "(//LABEL[@class='rz-chkbox-label'])[52]")]
        public IWebElement Currentrisks { get; set; }
        [FindsBy(How = How.XPath, Using = "(//SPAN[@class='rz-radiobutton-label'])[19]")]
        public IWebElement CCSRS { get; set; }
        [FindsBy(How = How.XPath, Using = "//span[normalize-space(text())='No (explain below)']")]
        public IWebElement CCSRSOAAT { get; set; }
        [FindsBy(How = How.XPath, Using = "(//LABEL[@class='rz-chkbox-label'])[59]")]
        public IWebElement Levelofrisk { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='263']")]
        public IWebElement Textarea13 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//LABEL[@class='rz-chkbox-label'])[64]")]
        public IWebElement Goal { get; set; }
        [FindsBy(How = How.XPath, Using = "(//SPAN[@class='rz-dropdown-label rz-inputtext rz-placeholder'])[3]")]
        public IWebElement Goalattainment { get; set; }
        [FindsBy(How = How.XPath, Using = "(//span[contains(@class,'rz-dropdown-label rz-inputtext')])[12]")]
        public IWebElement GoalattainmentOAAT { get; set; }
        [FindsBy(How = How.XPath, Using = "(//SPAN[@class='rz-dropdown-trigger-icon  rzi rzi-chevron-down'])[10]")]
        public IWebElement GoalattainmentSS { get; set; }
        [FindsBy(How = How.XPath, Using = "//span[text()='2-Much Improvement']")]
        public IWebElement Goalattainment1 { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='1946']")]
        public IWebElement Textarea14 { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='1450']")]
        public IWebElement Textarea141 { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='1451']")]
        public IWebElement Textarea142 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//SPAN[@class='rz-dropdown-trigger-icon  rzi rzi-chevron-down'])[10]")]
        public IWebElement Casestatus { get; set; }
        [FindsBy(How = How.XPath, Using = "(//span[contains(@class,'rz-dropdown-label rz-inputtext')])[13]")]
        public IWebElement CasestatusOAAT { get; set; }
        [FindsBy(How = How.XPath, Using = "//span[normalize-space()='Client to call back for session']")]
        public IWebElement Caseoption { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='1317']")]
        public IWebElement Textarea15 { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='263']")]
        public IWebElement Textarea16 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//LABEL[@class='rz-chkbox-label'])[27]")]
        public IWebElement Otherresources { get; set; }
        [FindsBy(How = How.XPath, Using = "(//LABEL[@class='rz-chkbox-label'])[20]")]
        public IWebElement Otherresources1 { get; set; }
        [FindsBy(How = How.XPath, Using = "//SPAN[@class='rz-button-text'][text()='Save Draft and Close']")]
        public IWebElement Save { get; set; }
        [FindsBy(How = How.CssSelector, Using = "li[aria-label='First Session Assessment - Counselling (Form)'] span")]
        public IWebElement Csessionform { get; set; }
        [FindsBy(How = How.CssSelector, Using = "li[aria-label='Attended'] span")]
        public IWebElement CAttendanceStatus { get; set; }
        [FindsBy(How = How.CssSelector, Using = "li[aria-label='In Person'] span")]
        public IWebElement CDeliveryMethodType { get; set; }
        [FindsBy(How = How.XPath, Using = "//span[normalize-space()='Add Event']")]
        public IWebElement AddCounselling { get; set; }
        [FindsBy(How = How.XPath, Using = "//span[contains(text(),'Yes – client consents')]")]
        public IWebElement CRadio1 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//SPAN[@class='rz-radiobutton-label'])[5]")]
        public IWebElement CRadio2 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//SPAN[@class='rz-radiobutton-label'])[8]")]
        public IWebElement CRadio3 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//SPAN[@class='rz-dropdown-label rz-inputtext rz-placeholder'])[2]")]
        public IWebElement Cselect { get; set; }
        [FindsBy(How = How.XPath, Using = "(//LI[@role='option'])[426]")]
        public IWebElement Cselect1 { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='Clients_Presenting_Issue_and_Events']")]
        public IWebElement Textarea17 { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='Clients_Functioning_and_Stressors']")]
        public IWebElement Textarea18 { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='491']")]
        public IWebElement Textarea181 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//SPAN[@class='rz-radiobutton-label'])[7]")]
        public IWebElement SSRadio1 { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='Clients_Employment_Status']")]
        public IWebElement Textarea19 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//SPAN[@class='rz-radiobutton-label'])[12]")]
        public IWebElement CCheckbox { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='Clients_Psychosocial_and_Family']")]
        public IWebElement Textarea20 { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='Clients_Sleep_Patterns']")]
        public IWebElement Textarea21 { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='Clients_Appetite']")]
        public IWebElement Textarea22 { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='Clients_Current_Mood']")]
        public IWebElement Textarea23 { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='Clients_Memory_Concentration']")]
        public IWebElement Textarea24 { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='Clients_Suicide_Ideation_Attempts']")]
        public IWebElement Textarea25 { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='Clients_Medical_Problems_Concerns']")]
        public IWebElement Textarea26 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//SPAN[@class='rz-radiobutton-label'])[13]")]
        public IWebElement CCheckbox1 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//LABEL[@class='rz-chkbox-label'])[2]")]
        public IWebElement Criskidentified { get; set; }
        [FindsBy(How = How.XPath, Using = "(//SPAN[@class='rz-dropdown-label rz-inputtext rz-placeholder'])[10]")]
        public IWebElement Cselect2 { get; set; }
        [FindsBy(How = How.XPath, Using = "//span[text()='Moderate']")]
        public IWebElement CRisk { get; set; }
        [FindsBy(How = How.XPath, Using = "(//SPAN[@class='rz-radiobutton-label'])[25]")]
        public IWebElement Cselect3 { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='Additional_Notes']")]
        public IWebElement Textarea27 { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='Goal_1']")]
        public IWebElement Textarea28 { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='Goal_Action_Plan_1']")]
        public IWebElement Textarea29 { get; set; }
        [FindsBy(How = How.XPath, Using = "//div[@id='-LzlusRpQE']")]
        public IWebElement Cattainment { get; set; }
        [FindsBy(How = How.XPath, Using = "(//LI[@role='option'])[526]")]
        public IWebElement Cattainment1 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//SPAN[@class='rz-dropdown-label rz-inputtext rz-placeholder'])[16]")]
        public IWebElement Ccasestatus { get; set; }
        [FindsBy(How = How.XPath, Using = "//span[normalize-space()='Client to schedule next session, as needed']")]
        public IWebElement Ccasestatus1 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//LABEL[@class='rz-chkbox-label'])[13]")]
        public IWebElement CCommunity { get; set; }
        [FindsBy(How = How.XPath, Using = "//label[normalize-space(text())='e-courses']")]
        public IWebElement CHHIResources { get; set; }
        [FindsBy(How = How.XPath, Using = "//SPAN[@class='rz-button-text'][text()='Save Draft and Close']")]
        public IWebElement CSave { get; set; }
        [FindsBy(How = How.XPath, Using = "//li[@aria-label='First Session Assessment (& Billing) Form - Depression Care']//span[1]")]
        public IWebElement Dsessionform { get; set; }
        [FindsBy(How = How.XPath, Using = "(//SPAN[@class='rz-radiobutton-label'])[7]")]
        public IWebElement DRadiobutton { get; set; }
        [FindsBy(How = How.XPath, Using = "(//SPAN[@class='rz-radiobutton-label'])[9]")]
        public IWebElement DCheckboxanxiety { get; set; }
        [FindsBy(How = How.XPath, Using = "(//SPAN[@class='rz-radiobutton-label'])[11]")]
        public IWebElement DRadiobutton1 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//LABEL[@class='rz-chkbox-label'])[2]")]
        public IWebElement DCheckbocbehaviour { get; set; }
        [FindsBy(How = How.XPath, Using = "(//SPAN[@class='rz-radiobutton-label'])[28]")]
        public IWebElement DCCRS { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='Additional_Notes']")]
        public IWebElement Textarea30 { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='Goal_1']")]
        public IWebElement Textarea31 { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='Goal_Action_Plan_1']")]
        public IWebElement Textarea32 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//LABEL[@class='rz-chkbox-label'])[9]")]
        public IWebElement DOutcome { get; set; }
        [FindsBy(How = How.XPath, Using = "//div[@class='rz-dropdown-trigger rz-corner-right']//span[1]")]
        public IWebElement SAddForm { get; set; }
        [FindsBy(How = How.XPath, Using = "//li[contains(@aria-label,'iCBT Counsellor-Assisted Session Note & Billing Form')]//span[1]")]
        public IWebElement SSessionForm { get; set; }
        [FindsBy(How = How.XPath, Using = "//li[contains(@aria-label,'Chat')]")]
        public IWebElement SDeliverytype { get; set; }
        [FindsBy(How = How.XPath, Using = "//label[contains(text(),'Yes – client consents')]")]
        public IWebElement SConsent { get; set; }
        [FindsBy(How = How.XPath, Using = "(//LABEL[@class='rz-chkbox-label'])[4]")]
        public IWebElement SYes { get; set; }
        [FindsBy(How = How.XPath, Using = "(//LABEL[@class='rz-chkbox-label'])[12]")]
        public IWebElement SRisks { get; set; }
        [FindsBy(How = How.XPath, Using = "(//LABEL[@class='rz-chkbox-label'])[14]")]
        public IWebElement SCCRS { get; set; }
        [FindsBy(How = How.XPath, Using = "(//LABEL[@class='rz-chkbox-label'])[24]")]
        public IWebElement SCommunityresources { get; set; }
        [FindsBy(How = How.XPath, Using = "//li[@aria-label='EMHC Subsequent Session Note & Billing Form v2']//span[1]")]
        public IWebElement SubEMHC { get; set; }
        [FindsBy(How = How.XPath, Using = "//li[@aria-label='ONE AT A TIME COUNSELLING (& Billing) FORM']//span[1]")]
        public IWebElement OAAT { get; set; }
        [FindsBy(How = How.XPath, Using = "//li[@aria-label='Single Session COUNSELLING (& Billing) FORM']//span[1]")]
        public IWebElement SingleSession { get; set; }
        [FindsBy(How = How.XPath, Using = "//span[normalize-space()='Administrative Case Note']")]
        public IWebElement AdminNote { get; set; }
        [FindsBy(How = How.XPath, Using = "//span[normalize-space()='Case Review/Request for Extension']")]
        public IWebElement CaseReview { get; set; }
        [FindsBy(How = How.XPath, Using = "//li[@aria-label='Case Close - Counselling']")]
        public IWebElement CaseClose { get; set; }
        [FindsBy(How = How.XPath, Using = "//li[@aria-label='Travel - Mileage']")]
        public IWebElement TravelExpense { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='Expense_Purpose']")]
        public IWebElement TravelExpense1 { get; set; }
        [FindsBy(How = How.XPath, Using = "//INPUT[@id='Num_of_KMs']")]
        public IWebElement TravelExpense2 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//span[contains(@class,'rz-dropdown-label rz-inputtext')])[2]")]
        public IWebElement CaseReview1 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//SPAN[@class='rz-dropdown-trigger-icon  rzi rzi-chevron-down'])[5]")]
        public IWebElement CaseClose1 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//li[@aria-label='01']//span)[2]")]
        public IWebElement CaseReview2 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//li[@aria-label='Yes']//span)[2]")]
        public IWebElement CaseClose2 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//span[contains(@class,'rz-dropdown-trigger-icon ')])[3]")]
        public IWebElement CaseReview3 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//SPAN[@class='rz-dropdown-trigger-icon  rzi rzi-chevron-down'])[6]")]
        public IWebElement CaseClose3 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//li[@aria-label='1']//span)[2]")]
        public IWebElement CaseReview4 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//li[@aria-label='Yes']//span)[2]")]
        public IWebElement CaseClose4 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//span[contains(@class,'rz-dropdown-label rz-inputtext')])[4]")]
        public IWebElement CaseReview5 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//label[@class='rz-chkbox-label'])[1]")]
        public IWebElement CaseClose5 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//li[@aria-label='01']//span)[2]")]
        public IWebElement CaseReview6 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//SPAN[@class='rz-dropdown-trigger-icon  rzi rzi-chevron-down'])[7]")]
        public IWebElement CaseClose6 { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='Treatment_Goal_1']")]
        public IWebElement CaseReview7 { get; set; }
        [FindsBy(How = How.XPath, Using = "//span[text()='Low']")]
        public IWebElement CaseClose7 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//span[contains(@class,'rz-dropdown-label rz-inputtext')])[5]")]
        public IWebElement CaseReview8 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//SPAN[@class='rz-dropdown-trigger-icon  rzi rzi-chevron-down'])[8]")]
        public IWebElement CaseClose8 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//li[@aria-label='2-Much Improvement']//span)[2]")]
        public IWebElement CaseReview9 { get; set; }
        [FindsBy(How = How.XPath, Using = "//span[text()='2-Much Improvement']")]
        public IWebElement CaseClose9 { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='Treatment_Goal_2']")]
        public IWebElement CaseReview10 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//span[contains(@class,'rz-dropdown-label rz-inputtext')])[6]")]
        public IWebElement CaseReview11 { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='Rationale']")]
        public IWebElement CaseReview12 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//span[@class='rz-radiobutton-label'])[1]")]
        public IWebElement CaseReview13 { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='Refer_To']")]
        public IWebElement CaseReview14 { get; set; }









        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='1377']")]
        public IWebElement Textarea333 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//span[@class='rz-radiobutton-label'])[3]")]
        public IWebElement SSEmployeesituation { get; set; }
        [FindsBy(How = How.XPath, Using = "(//LABEL[@class='rz-chkbox-label'])[10]")]
        public IWebElement SubEMHCCheckbox { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='1775']")]
        public IWebElement Textarea33 { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='1415']")]
        public IWebElement Text40 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//LABEL[@class='rz-chkbox-label'])[12]")]
        public IWebElement SUBEMHCPHQ { get; set; }
        [FindsBy(How = How.XPath, Using = "(//LABEL[@class='rz-chkbox-label'])[15]")]
        public IWebElement SUBEMHCGAD { get; set; }
        [FindsBy(How = How.XPath, Using = "(//LABEL[@class='rz-chkbox-label'])[18]")]
        public IWebElement SUBEMHCPCL { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='1754']")]
        public IWebElement Textarea34 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//LABEL[@class='rz-chkbox-label'])[21]")]
        public IWebElement SubEMHCCheckbox1 { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='1784']")]
        public IWebElement Textarea35 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//LABEL[@class='rz-chkbox-label'])[23]")]
        public IWebElement SubEMHCCheckbox2 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//LABEL[@class='rz-chkbox-label'])[30]")]
        public IWebElement SubEMHCCheckbox3 { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='1774']")]
        public IWebElement Textarea36 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//LABEL[@class='rz-chkbox-label'])[34]")]
        public IWebElement SubEMHCCheckbox4 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//LABEL[@class='rz-chkbox-label'])[39]")]
        public IWebElement SubEMHCCheckbox5 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//LABEL[@class='rz-chkbox-label'])[41]")]
        public IWebElement SubEMHCCheckbox6 { get; set; }
        [FindsBy(How = How.XPath, Using = "//li[@aria-label='Subsequent Session - Counselling (Form)']//span[1]")]
        public IWebElement SubCounseling { get; set; }
        [FindsBy(How = How.XPath, Using = "//span[normalize-space()='Attended']")]
        public IWebElement SubCounselingAttendance { get; set; }
        [FindsBy(How = How.XPath, Using = "//span[normalize-space()='In Person']")]
        public IWebElement SubCounselingDelivery { get; set; }
        [FindsBy(How = How.XPath, Using = "(//SPAN[@class='rz-radiobutton-label'])[3]")]
        public IWebElement SubCounselingConsent { get; set; }
        [FindsBy(How = How.XPath, Using = "(//SPAN[@class='rz-radiobutton-label'])[5]")]
        public IWebElement SubCounselingDisability { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='Current_Session_Note']")]
        public IWebElement Textarea37 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//LABEL[@class='rz-chkbox-label'])[2]")]
        public IWebElement SubCounselingBehaviour { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='Clients_Employment_Status']")]
        public IWebElement Textarea38 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//LABEL[@class='rz-chkbox-label'])[9]")]
        public IWebElement SubCounselingResources{ get; set; }
        [FindsBy(How = How.XPath, Using = "//li[@aria-label='Subsequent Session (& Billing) Form - Depression Care']//span[1]")]
        public IWebElement SubDepression { get; set; }
        [FindsBy(How = How.XPath, Using = "(//SPAN[@class='rz-radiobutton-label'])[5]")]
        public IWebElement SubDepressionTouchpoint { get; set; }
        [FindsBy(How = How.XPath, Using = "(//SPAN[@class='rz-radiobutton-label'])[7]")]
        public IWebElement SubDepressionDisability { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='Current_Session_Note']")]
        public IWebElement Textarea39 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//LABEL[@class='rz-chkbox-label'])[8]")]
        public IWebElement SubDepressionRisks { get; set; }
        [FindsBy(How = How.XPath, Using = "(//LABEL[@class='rz-chkbox-label'])[9]")]
        public IWebElement SubDepressionResources { get; set; }
        [FindsBy(How = How.XPath, Using = "//li[@aria-label='iCBT Note & Billing Form']")]
        public IWebElement SubSessionSentio { get; set; }
        [FindsBy(How = How.XPath, Using = "//span[normalize-space()='Attended']")]
        public IWebElement SubSessionSentioAttendance { get; set; }
        [FindsBy(How = How.XPath, Using = "//TEXTAREA[@id='1650']")]
        public IWebElement Textarea40 { get; set; }
        [FindsBy(How = How.XPath, Using = "(//LABEL[@class='rz-chkbox-label'])[4]")]
        public IWebElement SubSessionSentioDisability { get; set; }
        [FindsBy(How = How.XPath, Using = "(//LABEL[@class='rz-chkbox-label'])[12]")]
        public IWebElement SubSessionSentioRisks { get; set; }
        [FindsBy(How = How.XPath, Using = "(//LABEL[@class='rz-chkbox-label'])[14]")]
        public IWebElement SubSessionSentioSafetyplan { get; set; }
        [FindsBy(How = How.XPath, Using = "(//LABEL[@class='rz-chkbox-label'])[21]")]
        public IWebElement SubSessionSentioResources { get; set; }
        [FindsBy(How = How.XPath, Using = "//li[@aria-label='Email']")]
        public IWebElement SubSessionSentioDelivery { get; set; }

    }
}
