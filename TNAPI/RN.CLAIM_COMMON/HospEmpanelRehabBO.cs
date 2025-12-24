using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for HospEmpanelRehabBO
/// </summary>
public class HospEmpanelRehabBO
{
    #region CONSTRUCTOR
    public HospEmpanelRehabBO()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PRIVATE VARIABLE
    private string _REFNO = string.Empty;
    private string _HID = "";

    //#region fileupload
    //private string _PDF1 = string.Empty;
    //private string _PDF2 = string.Empty;
    //private string _PDF3 = string.Empty;
    //private string _PDF4 = string.Empty;
    //private string _PDF5 = string.Empty;
    //private string _PDF6 = string.Empty;
    //private string _PDF7 = string.Empty;
    //private string _PDF8 = string.Empty;
    //#endregion

    #region Rehabilitation Therapy Eligibility
    private string _Elig_Society_NGO = string.Empty;
    private string _Elig_Dept_Rehab = string.Empty;
    private string _Elig_expe_specf_domain = string.Empty;
    #endregion

    #region Doc For Eligibility
    private string _DocElig_Society_8A = string.Empty;
    private string _DocElig_list_benf = string.Empty;
    private string _DocElig_anna_report = string.Empty;
    private string _DocElig_Det_Infra = string.Empty;
    private string _DocElig_Det_Staff = string.Empty;
    #endregion

    #region Infra Requirement
    private string _InfraReq_En_Wait = string.Empty;
    private string _InfraReq_Psy_Assess = string.Empty;
    private string _InfraReq_Child_Frd = string.Empty;
    private string _InfraReq_Dis_Brd = string.Empty;
    private string _InfraReq_Gender_Specf = string.Empty;
    private string _InfraReq_Ply_Area = string.Empty;
    private string _InfraReq_Ramp = string.Empty;
    private string _InfraReq_speak_sys = string.Empty;
    private string _InfraReq_Fir_Safe = string.Empty;
    private string _InfraReq_Sep_Therapy = string.Empty;
    private string _InfraReq_Age_Chair = string.Empty;
    private string _InfraReq_Cupboards = string.Empty;
    private string _InfraReq_Flooring = string.Empty;
    private string _InfraReq_Height = string.Empty;
    private string _InfraReq_Racks = string.Empty;
    private string _InfraReq_Signages = string.Empty;
    private string _InfraReq_Water = string.Empty;
    private string _InfraReq_Recent_Fire = string.Empty;
    #endregion

    #region Rehabilitation Staff
    private string _Reh_Staf_MD_PMR = string.Empty;
    private string _Reh_Staf_Occup = string.Empty;
    private string _Reh_Staf_spl_edu = string.Empty;
    private string _Reh_Staf_Med_Doc = string.Empty;
    private string _Reh_Staf_Neuro = string.Empty;
    private string _Reh_Staf_physio = string.Empty;
    private string _Reh_Staf_speech_lang = string.Empty;
    private string _Reh_Staf_vocat = string.Empty;
    private string _Reh_Staf_Paedi = string.Empty;
    #endregion

    #region Other staff
    private string _Othe_Staf_un_Head = string.Empty;
    private string _Othe_Staf_clr_Staf = string.Empty;
    private string _Othe_Staf_securt = string.Empty;
    private string _Othe_Staf_Soc_Wrk = string.Empty;
    private string _Othe_Staf_HusKeep = string.Empty;
    #endregion   

    #endregion

    #region PUBLIC PROPERTIES
    public string REFNO
    {
        get { return _REFNO; }
        set { _REFNO = value; }
    }
    public string HID
    {
        get { return _HID; }
        set { _HID = value; }
    }

    //#region fileupload

    //public string PDF1
    //{
    //    get { return _PDF1; }
    //    set { _PDF1 = value; }
    //}

    //public string PDF2
    //{
    //    get { return _PDF2; }
    //    set { _PDF2 = value; }
    //}

    //public string PDF3
    //{
    //    get { return _PDF3; }
    //    set { _PDF3 = value; }
    //}

    //public string PDF4
    //{
    //    get { return _PDF4; }
    //    set { _PDF4 = value; }
    //}

    //public string PDF5
    //{
    //    get { return _PDF5; }
    //    set { _PDF5 = value; }
    //}

    //public string PDF6
    //{
    //    get { return _PDF6; }
    //    set { _PDF6 = value; }
    //}

    //public string PDF7
    //{
    //    get { return _PDF7; }
    //    set { _PDF7 = value; }
    //}

    //public string PDF8
    //{
    //    get { return _PDF8; }
    //    set { _PDF8 = value; }
    //}
    //#endregion

    #region Rehabilitation Therapy Eligibility
    public string Elig_Society_NGO
    {
        get { return _Elig_Society_NGO; }
        set { _Elig_Society_NGO = value; }
    }

    public string Elig_Dept_Rehab
    {
        get { return _Elig_Dept_Rehab; }
        set { _Elig_Dept_Rehab = value; }
    }

    public string Elig_expe_specf_domain
    {
        get { return _Elig_expe_specf_domain; }
        set { _Elig_expe_specf_domain = value; }
    }
    #endregion

    #region Doc For Eligibility
    public string DocElig_Society_8A
    {
        get { return _DocElig_Society_8A; }
        set { _DocElig_Society_8A = value; }
    }

    public string DocElig_list_benf
    {
        get { return _DocElig_list_benf; }
        set { _DocElig_list_benf = value; }
    }

    public string DocElig_anna_report
    {
        get { return _DocElig_anna_report; }
        set { _DocElig_anna_report = value; }
    }

    public string DocElig_Det_Infra
    {
        get { return _DocElig_Det_Infra; }
        set { _DocElig_Det_Infra = value; }
    }

    public string DocElig_Det_Staff
    {
        get { return _DocElig_Det_Staff; }
        set { _DocElig_Det_Staff = value; }
    }

    #endregion

    #region Infra Requirement
    public string InfraReq_En_Wait
    {
        get { return _InfraReq_En_Wait; }
        set { _InfraReq_En_Wait = value; }
    }
    public string InfraReq_Psy_Assess
    {
        get { return _InfraReq_Psy_Assess; }
        set { _InfraReq_Psy_Assess = value; }
    }
    public string InfraReq_Child_Frd
    {
        get { return _InfraReq_Child_Frd; }
        set { _InfraReq_Child_Frd = value; }
    }
    public string InfraReq_Dis_Brd
    {
        get { return _InfraReq_Dis_Brd; }
        set { _InfraReq_Dis_Brd = value; }
    }
    public string InfraReq_Gender_Specf
    {
        get { return _InfraReq_Gender_Specf; }
        set { _InfraReq_Gender_Specf = value; }
    }
    public string InfraReq_Ply_Area
    {
        get { return _InfraReq_Ply_Area; }
        set { _InfraReq_Ply_Area = value; }
    }
    public string InfraReq_Ramp
    {
        get { return _InfraReq_Ramp; }
        set { _InfraReq_Ramp = value; }
    }
    public string InfraReq_speak_sys
    {
        get { return _InfraReq_speak_sys; }
        set { _InfraReq_speak_sys = value; }
    }
    public string InfraReq_Fir_Safe
    {
        get { return _InfraReq_Fir_Safe; }
        set { _InfraReq_Fir_Safe = value; }
    }
    public string InfraReq_Sep_Therapy
    {
        get { return _InfraReq_Sep_Therapy; }
        set { _InfraReq_Sep_Therapy = value; }
    }
    public string InfraReq_Age_Chair
    {
        get { return _InfraReq_Age_Chair; }
        set { _InfraReq_Age_Chair = value; }
    }
    public string InfraReq_Cupboards
    {
        get { return _InfraReq_Cupboards; }
        set { _InfraReq_Cupboards = value; }
    }
    public string InfraReq_Flooring
    {
        get { return _InfraReq_Flooring; }
        set { _InfraReq_Flooring = value; }
    }
    public string InfraReq_Height
    {
        get { return _InfraReq_Height; }
        set { _InfraReq_Height = value; }
    }
    public string InfraReq_Racks
    {
        get { return _InfraReq_Racks; }
        set { _InfraReq_Racks = value; }
    }
    public string InfraReq_Signages
    {
        get { return _InfraReq_Signages; }
        set { _InfraReq_Signages = value; }
    }
    public string InfraReq_Water
    {
        get { return _InfraReq_Water; }
        set { _InfraReq_Water = value; }
    }
    public string InfraReq_Recent_Fire
    {
        get { return _InfraReq_Recent_Fire; }
        set { _InfraReq_Recent_Fire = value; }
    }
    #endregion

    #region Rehabilitation Staff
    public string Reh_Staf_MD_PMR
    {
        get { return _Reh_Staf_MD_PMR; }
        set { _Reh_Staf_MD_PMR = value; }
    }
    public string Reh_Staf_Occup
    {
        get { return _Reh_Staf_Occup; }
        set { _Reh_Staf_Occup = value; }
    }
    public string Reh_Staf_spl_edu
    {
        get { return _Reh_Staf_spl_edu; }
        set { _Reh_Staf_spl_edu = value; }
    }
    public string Reh_Staf_Med_Doc
    {
        get { return _Reh_Staf_Med_Doc; }
        set { _Reh_Staf_Med_Doc = value; }
    }
    public string Reh_Staf_Neuro
    {
        get { return _Reh_Staf_Neuro; }
        set { _Reh_Staf_Neuro = value; }
    }
    public string Reh_Staf_physio
    {
        get { return _Reh_Staf_physio; }
        set { _Reh_Staf_physio = value; }
    }
    public string Reh_Staf_speech_lang
    {
        get { return _Reh_Staf_speech_lang; }
        set { _Reh_Staf_speech_lang = value; }
    }
    public string Reh_Staf_vocat
    {
        get { return _Reh_Staf_vocat; }
        set { _Reh_Staf_vocat = value; }
    }
    public string Reh_Staf_Paedi
    {
        get { return _Reh_Staf_Paedi; }
        set { _Reh_Staf_Paedi = value; }
    }
    #endregion

    #region Other staff
    public string Othe_Staf_un_Head
    {
        get { return _Othe_Staf_un_Head; }
        set { _Othe_Staf_un_Head = value; }
    }
    public string Othe_Staf_clr_Staf
    {
        get { return _Othe_Staf_clr_Staf; }
        set { _Othe_Staf_clr_Staf = value; }
    }
    public string Othe_Staf_securt
    {
        get { return _Othe_Staf_securt; }
        set { _Othe_Staf_securt = value; }
    }
    public string Othe_Staf_Soc_Wrk
    {
        get { return _Othe_Staf_Soc_Wrk; }
        set { _Othe_Staf_Soc_Wrk = value; }
    }
    public string Othe_Staf_HusKeep
    {
        get { return _Othe_Staf_HusKeep; }
        set { _Othe_Staf_HusKeep = value; }
    }
    #endregion
    #region PDFs
    public string pdf1 { get; set; }
    public string pdf2 { get; set; }
    public string pdf3 { get; set; }
    public string pdf4 { get; set; }
    public string pdf5 { get; set; }
    public string pdf6 { get; set; }
    public string pdf7 { get; set; }
    public string pdf8 { get; set; }
    #endregion
    #endregion
}
public class HospEmpanelRehab1BO
{
    #region CONSTRUCTOR
    public HospEmpanelRehab1BO()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PRIVATE VARIABLE

    #region Sensory Integration
    private string _Sen_Intg_sensory_intr = string.Empty;
    private string _Sen_Intg_wall_mount = string.Empty;
    private string _Sen_Intg_smell_integr = string.Empty;
    private string _Sen_Intg_interactive_touch = string.Empty;
    private string _Sen_Intg_brush_touch = string.Empty;
    private string _Sen_Intg_color_beat = string.Empty;
    private string _Sen_Intg_dance_light = string.Empty;
    private string _Sen_Intg_vibra_bdy = string.Empty;
    private string _Sen_Intg_inter_lock = string.Empty;
    private string _Sen_Intg_floorsim = string.Empty;
    private string _Sen_Intg_material_sound = string.Empty;
    private string _Sen_Intg_visual_sen = string.Empty;
    private string _Sen_Intg_sen_motor = string.Empty;
    private string _Sen_Intg_scooter_brd = string.Empty;
    private string _Sen_Intg_adp_stool = string.Empty;
    private string _Sen_Intg_radium = string.Empty;
    private string _Sen_Intg_visual_toys = string.Empty;
    #endregion

    #region Neurological Conditioning CP
    private string _neuro_log_treat_equip = string.Empty;
    private string _neuro_log_bol = string.Empty;
    private string _neuro_log_para_craw = string.Empty;
    private string _neuro_log_par_small = string.Empty;
    private string _neuro_log_elbow = string.Empty;
    private string _neuro_log_adl_train_dum = string.Empty;
    private string _neuro_log_adl_mtech = string.Empty;
    private string _neuro_log_door = string.Empty;
    private string _neuro_log_dum_dress = string.Empty;
    private string _neuro_log_toy = string.Empty;
    private string _neuro_log_swivel = string.Empty;
    private string _neuro_log_reach = string.Empty;
    private string _neuro_log_adaptive = string.Empty;
    private string _neuro_log_pop = string.Empty;
    private string _neuro_log_little = string.Empty;
    private string _neuro_log_soft_ball = string.Empty;
    private string _neuro_log_co_eletric = string.Empty;
    private string _neuro_log_little_big = string.Empty;
    private string _neuro_log_check_brd = string.Empty;
    private string _neuro_log_sand_water = string.Empty;
    private string _neuro_log_therband = string.Empty;
    private string _neuro_log_dura_foam = string.Empty;
    private string _neuro_log_edu_water = string.Empty;
    private string _neuro_log_edu_pic = string.Empty;
    private string _neuro_log_stamp_veg = string.Empty;
    private string _neuro_log_stamp_wild = string.Empty;
    private string _neuro_log_stamp_transport = string.Empty;
    private string _neuro_log_edu_wooden = string.Empty;
    private string _neuro_log_grown_plant = string.Empty;
    private string _neuro_log_foot = string.Empty;
    private string _neuro_log_lack = string.Empty;
    private string _neuro_log_footstep = string.Empty;
    private string _neuro_log_season = string.Empty;

    private string _neuro_log_pro_wedg = string.Empty;
    private string _neuro_log_stan_frame = string.Empty;
    private string _neuro_log_recip = string.Empty;
    private string _neuro_log_elbow_crut = string.Empty;
    private string _neuro_log_bean_bag = string.Empty;
    private string _neuro_log_adl_train_door = string.Empty;
    private string _neuro_log_dress_frame = string.Empty;
    private string _neuro_log_cloth_clip = string.Empty;
    private string _neuro_log_gar_diff = string.Empty;
    private string _neuro_log_rock_bottom = string.Empty;
    private string _neuro_log_pen_hold = string.Empty;
    private string _neuro_log_plate = string.Empty;
    private string _neuro_log_peg = string.Empty;
    private string _neuro_log_clay = string.Empty;
    private string _neuro_log_coin = string.Empty;
    private string _neuro_log_hand_exce = string.Empty;
    private string _neuro_log_mag_peg = string.Empty;
    private string _neuro_log_cont_pass = string.Empty;
    private string _neuro_log_fin_ext = string.Empty;
    private string _neuro_log_ball = string.Empty;
    private string _neuro_log_brd_50 = string.Empty;
    private string _neuro_log_spl_6col = string.Empty;
    private string _neuro_log_flash = string.Empty;
    private string _neuro_log_clk_frame = string.Empty;
    private string _neuro_log_stamp_frt = string.Empty;
    private string _neuro_log_stamp_dom = string.Empty;
    private string _neuro_log_wood_num = string.Empty;
    private string _neuro_log_day_brid = string.Empty;
    private string _neuro_log_hadprnt = string.Empty;
    private string _neuro_log_odd = string.Empty;
    private string _neuro_log_daily_kit = string.Empty;
    private string _neuro_log_fest_stry = string.Empty;

    #endregion

    #region Intellectual Disabilities
    private string _IntllDis_wood_59_20 = string.Empty;
    private string _IntllDis_spl_des_6 = string.Empty;
    private string _IntllDis_1flash = string.Empty;
    private string _IntllDis_clk_face = string.Empty;
    private string _IntllDis_stamp_frt = string.Empty;
    private string _IntllDis_stamp_dom = string.Empty;
    private string _IntllDis_wood_num = string.Empty;
    private string _IntllDis_daybride = string.Empty;
    private string _IntllDis_hndprnt = string.Empty;
    private string _IntllDis_odd_even = string.Empty;
    private string _IntllDis_foot_20_shape = string.Empty;
    private string _IntllDis_wear = string.Empty;
    private string _IntllDis_25word = string.Empty;
    private string _IntllDis_daily = string.Empty;
    private string _IntllDis_filp_chrt = string.Empty;
    private string _IntllDis_manul = string.Empty;
    private string _IntllDis_grade = string.Empty;
    private string _IntllDis_tech_learn = string.Empty;
    private string _IntllDis_grade_level = string.Empty;
    private string _IntllDis_fun_asse = string.Empty;
    private string _IntllDis_develp_screen = string.Empty;
    private string _IntllDis_ind_scale = string.Empty;

    private string _IntllDis_edu_water = string.Empty;
    private string _IntllDis_edu_pic = string.Empty;
    private string _IntllDis_stamp_veg = string.Empty;
    private string _IntllDis_stamp_wild = string.Empty;
    private string _IntllDis_stamp_trans = string.Empty;
    private string _IntllDis_edu_wood = string.Empty;
    private string _IntllDis_grw_plant = string.Empty;
    private string _IntllDis_foot_11_20 = string.Empty;
    private string _IntllDis_lack_3 = string.Empty;
    private string _IntllDis_fest_sqz = string.Empty;
    private string _IntllDis_25_pic = string.Empty;
    private string _IntllDis_25_word = string.Empty;
    private string _IntllDis_mod_chair = string.Empty;
    private string _IntllDis_wordbook = string.Empty;
    private string _IntllDis_stick = string.Empty;
    private string _IntllDis_geo_shape = string.Empty;
    private string _IntllDis_cai = string.Empty;
    private string _IntllDis_GLAD = string.Empty;
    private string _IntllDis_MISIC = string.Empty;
    private string _IntllDis_VSMS = string.Empty;
    private string _IntllDis_CARS = string.Empty;

    #endregion

    #endregion

    #region PUBLIC PROPERTIES

    #region Sensory Integration
    public string Sen_Intg_sensory_intr
    {
        get { return _Sen_Intg_sensory_intr; }
        set { _Sen_Intg_sensory_intr = value; }
    }
    public string Sen_Intg_wall_mount
    {
        get { return _Sen_Intg_wall_mount; }
        set { _Sen_Intg_wall_mount = value; }
    }
    public string Sen_Intg_smell_integr
    {
        get { return _Sen_Intg_smell_integr; }
        set { _Sen_Intg_smell_integr = value; }
    }
    public string Sen_Intg_interactive_touch
    {
        get { return _Sen_Intg_interactive_touch; }
        set { _Sen_Intg_interactive_touch = value; }
    }
    public string Sen_Intg_brush_touch
    {
        get { return _Sen_Intg_brush_touch; }
        set { _Sen_Intg_brush_touch = value; }
    }
    public string Sen_Intg_color_beat
    {
        get { return _Sen_Intg_color_beat; }
        set { _Sen_Intg_color_beat = value; }
    }
    public string Sen_Intg_dance_light
    {
        get { return _Sen_Intg_dance_light; }
        set { _Sen_Intg_dance_light = value; }
    }
    public string Sen_Intg_vibra_bdy
    {
        get { return _Sen_Intg_vibra_bdy; }
        set { _Sen_Intg_vibra_bdy = value; }
    }
    public string Sen_Intg_inter_lock
    {
        get { return _Sen_Intg_inter_lock; }
        set { _Sen_Intg_inter_lock = value; }
    }
    public string Sen_Intg_floorsim
    {
        get { return _Sen_Intg_floorsim; }
        set { _Sen_Intg_floorsim = value; }
    }
    public string Sen_Intg_material_sound
    {
        get { return _Sen_Intg_material_sound; }
        set { _Sen_Intg_material_sound = value; }
    }
    public string Sen_Intg_visual_sen
    {
        get { return _Sen_Intg_visual_sen; }
        set { _Sen_Intg_visual_sen = value; }
    }
    public string Sen_Intg_sen_motor
    {
        get { return _Sen_Intg_sen_motor; }
        set { _Sen_Intg_sen_motor = value; }
    }
    public string Sen_Intg_scooter_brd
    {
        get { return _Sen_Intg_scooter_brd; }
        set { _Sen_Intg_scooter_brd = value; }
    }
    public string Sen_Intg_adp_stool
    {
        get { return _Sen_Intg_adp_stool; }
        set { _Sen_Intg_adp_stool = value; }
    }
    public string Sen_Intg_radium
    {
        get { return _Sen_Intg_radium; }
        set { _Sen_Intg_radium = value; }
    }
    public string Sen_Intg_visual_toys
    {
        get { return _Sen_Intg_visual_toys; }
        set { _Sen_Intg_visual_toys = value; }
    }
    #endregion

    #region Neurological Conditioning CP
    public string neuro_log_treat_equip { get { return _neuro_log_treat_equip; } set { _neuro_log_treat_equip = value; } }
    public string neuro_log_bol { get { return _neuro_log_bol; } set { _neuro_log_bol = value; } }
    public string neuro_log_para_craw { get { return _neuro_log_para_craw; } set { _neuro_log_para_craw = value; } }
    public string neuro_log_par_small { get { return _neuro_log_par_small; } set { _neuro_log_par_small = value; } }
    public string neuro_log_elbow
    {
        get { return _neuro_log_elbow; }
        set { _neuro_log_elbow = value; }
    }
    public string neuro_log_adl_train_dum
    {
        get { return _neuro_log_adl_train_dum; }
        set { _neuro_log_adl_train_dum = value; }
    }
    public string neuro_log_adl_mtech
    {
        get { return _neuro_log_adl_mtech; }
        set { _neuro_log_adl_mtech = value; }
    }
    public string neuro_log_door
    {
        get { return _neuro_log_door; }
        set { _neuro_log_door = value; }

    }
    public string neuro_log_dum_dress
    {
        get { return _neuro_log_dum_dress; }
        set { _neuro_log_dum_dress = value; }
    }

    public string neuro_log_toy
    {
        get { return _neuro_log_toy; }
        set { _neuro_log_toy = value; }
    }
    public string neuro_log_swivel
    {
        get { return _neuro_log_swivel; }
        set { _neuro_log_swivel = value; }
    }
    public string neuro_log_reach
    {
        get { return _neuro_log_reach; }
        set { _neuro_log_reach = value; }
    }
    public string neuro_log_adaptive
    {
        get { return _neuro_log_adaptive; }
        set { _neuro_log_adaptive = value; }
    }
    public string neuro_log_pop
    {
        get { return _neuro_log_pop; }
        set { _neuro_log_pop = value; }
    }
    public string neuro_log_little
    { get { return _neuro_log_little; } set { _neuro_log_little = value; } }
    public string neuro_log_soft_ball { get { return _neuro_log_soft_ball; } set { _neuro_log_soft_ball = value; } }
    public string neuro_log_co_eletric { get { return _neuro_log_co_eletric; } set { _neuro_log_co_eletric = value; } }
    public string neuro_log_little_big { get { return _neuro_log_little_big; } set { _neuro_log_little_big = value; } }
    public string neuro_log_check_brd { get { return _neuro_log_check_brd; } set { _neuro_log_check_brd = value; } }
    public string neuro_log_sand_water { get { return _neuro_log_sand_water; } set { _neuro_log_sand_water = value; } }
    public string neuro_log_therband { get { return _neuro_log_therband; } set { _neuro_log_therband = value; } }
    public string neuro_log_dura_foam { get { return _neuro_log_dura_foam; } set { _neuro_log_dura_foam = value; } }
    public string neuro_log_edu_water { get { return _neuro_log_edu_water; } set { _neuro_log_edu_water = value; } }
    public string neuro_log_edu_pic { get { return _neuro_log_edu_pic; } set { _neuro_log_edu_pic = value; } }
    public string neuro_log_stamp_veg { get { return _neuro_log_stamp_veg; } set { _neuro_log_stamp_veg = value; } }
    public string neuro_log_stamp_wild { get { return _neuro_log_stamp_wild; } set { _neuro_log_stamp_wild = value; } }
    public string neuro_log_stamp_transport { get { return _neuro_log_stamp_transport; } set { _neuro_log_stamp_transport = value; } }
    public string neuro_log_edu_wooden { get { return _neuro_log_edu_wooden; } set { _neuro_log_edu_wooden = value; } }
    public string neuro_log_grown_plant { get { return _neuro_log_grown_plant; } set { _neuro_log_grown_plant = value; } }
    public string neuro_log_foot { get { return _neuro_log_foot; } set { _neuro_log_foot = value; } }
    public string neuro_log_lack { get { return _neuro_log_lack; } set { _neuro_log_lack = value; } }
    public string neuro_log_footstep { get { return _neuro_log_footstep; } set { _neuro_log_footstep = value; } }
    public string neuro_log_season { get { return _neuro_log_season; } set { _neuro_log_season = value; } }

    public string neuro_log_pro_wedg { get { return _neuro_log_pro_wedg; } set { _neuro_log_pro_wedg = value; } }
    public string neuro_log_stan_frame { get { return _neuro_log_stan_frame; } set { _neuro_log_stan_frame = value; } }
    public string neuro_log_recip { get { return _neuro_log_recip; } set { _neuro_log_recip = value; } }
    public string neuro_log_elbow_crut { get { return _neuro_log_elbow_crut; } set { _neuro_log_elbow_crut = value; } }
    public string neuro_log_bean_bag { get { return _neuro_log_bean_bag; } set { _neuro_log_bean_bag = value; } }
    public string neuro_log_adl_train_door { get { return _neuro_log_adl_train_door; } set { _neuro_log_adl_train_door = value; } }
    public string neuro_log_dress_frame { get { return _neuro_log_dress_frame; } set { _neuro_log_dress_frame = value; } }
    public string neuro_log_cloth_clip { get { return _neuro_log_cloth_clip; } set { _neuro_log_cloth_clip = value; } }
    public string neuro_log_gar_diff { get { return _neuro_log_gar_diff; } set { _neuro_log_gar_diff = value; } }
    public string neuro_log_rock_bottom { get { return _neuro_log_rock_bottom; } set { _neuro_log_rock_bottom = value; } }
    public string neuro_log_pen_hold { get { return _neuro_log_pen_hold; } set { _neuro_log_pen_hold = value; } }
    public string neuro_log_plate { get { return _neuro_log_plate; } set { _neuro_log_plate = value; } }
    public string neuro_log_peg { get { return _neuro_log_peg; } set { _neuro_log_peg = value; } }
    public string neuro_log_clay { get { return _neuro_log_clay; } set { _neuro_log_clay = value; } }
    public string neuro_log_coin { get { return _neuro_log_coin; } set { _neuro_log_coin = value; } }
    public string neuro_log_hand_exce { get { return _neuro_log_hand_exce; } set { _neuro_log_hand_exce = value; } }
    public string neuro_log_mag_peg { get { return _neuro_log_mag_peg; } set { _neuro_log_mag_peg = value; } }
    public string neuro_log_cont_pass { get { return _neuro_log_cont_pass; } set { _neuro_log_cont_pass = value; } }
    public string neuro_log_fin_ext { get { return _neuro_log_fin_ext; } set { _neuro_log_fin_ext = value; } }
    public string neuro_log_ball { get { return _neuro_log_ball; } set { _neuro_log_ball = value; } }
    public string neuro_log_brd_50 { get { return _neuro_log_brd_50; } set { _neuro_log_brd_50 = value; } }
    public string neuro_log_spl_6col { get { return _neuro_log_spl_6col; } set { _neuro_log_spl_6col = value; } }
    public string neuro_log_flash { get { return _neuro_log_flash; } set { _neuro_log_flash = value; } }
    public string neuro_log_clk_frame { get { return _neuro_log_clk_frame; } set { _neuro_log_clk_frame = value; } }
    public string neuro_log_stamp_frt { get { return _neuro_log_stamp_frt; } set { _neuro_log_stamp_frt = value; } }
    public string neuro_log_stamp_dom { get { return _neuro_log_stamp_dom; } set { _neuro_log_stamp_dom = value; } }
    public string neuro_log_wood_num { get { return _neuro_log_wood_num; } set { _neuro_log_wood_num = value; } }
    public string neuro_log_day_brid { get { return _neuro_log_day_brid; } set { _neuro_log_day_brid = value; } }
    public string neuro_log_hadprnt { get { return _neuro_log_hadprnt; } set { _neuro_log_hadprnt = value; } }
    public string neuro_log_odd { get { return _neuro_log_odd; } set { _neuro_log_odd = value; } }
    public string neuro_log_daily_kit { get { return _neuro_log_daily_kit; } set { _neuro_log_daily_kit = value; } }
    public string neuro_log_fest_stry { get { return _neuro_log_fest_stry; } set { _neuro_log_fest_stry = value; } }

    #endregion

    #region Intellectual Disabilities
    public string IntllDis_wood_59_20 { get { return _IntllDis_wood_59_20; } set { _IntllDis_wood_59_20 = value; } }
    public string IntllDis_spl_des_6 { get { return _IntllDis_spl_des_6; } set { _IntllDis_spl_des_6 = value; } }
    public string IntllDis_1flash { get { return _IntllDis_1flash; } set { _IntllDis_1flash = value; } }
    public string IntllDis_clk_face { get { return _IntllDis_clk_face; } set { _IntllDis_clk_face = value; } }
    public string IntllDis_stamp_frt { get { return _IntllDis_stamp_frt; } set { _IntllDis_stamp_frt = value; } }
    public string IntllDis_stamp_dom { get { return _IntllDis_stamp_dom; } set { _IntllDis_stamp_dom = value; } }
    public string IntllDis_wood_num { get { return _IntllDis_wood_num; } set { _IntllDis_wood_num = value; } }
    public string IntllDis_daybride { get { return _IntllDis_daybride; } set { _IntllDis_daybride = value; } }
    public string IntllDis_hndprnt { get { return _IntllDis_hndprnt; } set { _IntllDis_hndprnt = value; } }
    public string IntllDis_odd_even { get { return _IntllDis_odd_even; } set { _IntllDis_odd_even = value; } }
    public string IntllDis_foot_20_shape { get { return _IntllDis_foot_20_shape; } set { _IntllDis_foot_20_shape = value; } }
    public string IntllDis_wear { get { return _IntllDis_wear; } set { _IntllDis_wear = value; } }
    public string IntllDis_25word { get { return _IntllDis_25word; } set { _IntllDis_25word = value; } }
    public string IntllDis_daily { get { return _IntllDis_daily; } set { _IntllDis_daily = value; } }
    public string IntllDis_filp_chrt { get { return _IntllDis_filp_chrt; } set { _IntllDis_filp_chrt = value; } }
    public string IntllDis_manul { get { return _IntllDis_manul; } set { _IntllDis_manul = value; } }
    public string IntllDis_grade { get { return _IntllDis_grade; } set { _IntllDis_grade = value; } }
    public string IntllDis_tech_learn { get { return _IntllDis_tech_learn; } set { _IntllDis_tech_learn = value; } }
    public string IntllDis_grade_level { get { return _IntllDis_grade_level; } set { _IntllDis_grade_level = value; } }
    public string IntllDis_fun_asse { get { return _IntllDis_fun_asse; } set { _IntllDis_fun_asse = value; } }
    public string IntllDis_develp_screen { get { return _IntllDis_develp_screen; } set { _IntllDis_develp_screen = value; } }
    public string IntllDis_ind_scale { get { return _IntllDis_ind_scale; } set { _IntllDis_ind_scale = value; } }

    public string IntllDis_edu_water { get { return _IntllDis_edu_water; } set { _IntllDis_edu_water = value; } }
    public string IntllDis_edu_pic { get { return _IntllDis_edu_pic; } set { _IntllDis_edu_pic = value; } }
    public string IntllDis_stamp_veg { get { return _IntllDis_stamp_veg; } set { _IntllDis_stamp_veg = value; } }
    public string IntllDis_stamp_wild { get { return _IntllDis_stamp_wild; } set { _IntllDis_stamp_wild = value; } }
    public string IntllDis_stamp_trans { get { return _IntllDis_stamp_trans; } set { _IntllDis_stamp_trans = value; } }
    public string IntllDis_edu_wood { get { return _IntllDis_edu_wood; } set { _IntllDis_edu_wood = value; } }
    public string IntllDis_grw_plant { get { return _IntllDis_grw_plant; } set { _IntllDis_grw_plant = value; } }
    public string IntllDis_foot_11_20 { get { return _IntllDis_foot_11_20; } set { _IntllDis_foot_11_20 = value; } }
    public string IntllDis_lack_3 { get { return _IntllDis_lack_3; } set { _IntllDis_lack_3 = value; } }
    public string IntllDis_fest_sqz { get { return _IntllDis_fest_sqz; } set { _IntllDis_fest_sqz = value; } }
    public string IntllDis_25_pic { get { return _IntllDis_25_pic; } set { _IntllDis_25_pic = value; } }
    public string IntllDis_25_word { get { return _IntllDis_25_word; } set { _IntllDis_25_word = value; } }
    public string IntllDis_mod_chair { get { return _IntllDis_mod_chair; } set { _IntllDis_mod_chair = value; } }
    public string IntllDis_wordbook { get { return _IntllDis_wordbook; } set { _IntllDis_wordbook = value; } }
    public string IntllDis_stick { get { return _IntllDis_stick; } set { _IntllDis_stick = value; } }
    public string IntllDis_geo_shape { get { return _IntllDis_geo_shape; } set { _IntllDis_geo_shape = value; } }
    public string IntllDis_cai { get { return _IntllDis_cai; } set { _IntllDis_cai = value; } }
    public string IntllDis_GLAD { get { return _IntllDis_GLAD; } set { _IntllDis_GLAD = value; } }
    public string IntllDis_MISIC { get { return _IntllDis_MISIC; } set { _IntllDis_MISIC = value; } }
    public string IntllDis_VSMS { get { return _IntllDis_VSMS; } set { _IntllDis_VSMS = value; } }
    public string IntllDis_CARS { get { return _IntllDis_CARS; } set { _IntllDis_CARS = value; } }
    public string refNo { get; set; }
    public string hid { get; set; }
    #endregion

    #endregion
}
public class HospEmpanelRehab2BO
{
    #region CONSTRUCTOR
    public HospEmpanelRehab2BO()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PRIVATE VARIABLE

    #region Occupational Therapy
    private string _Occ_Ther_Thr_Ball = string.Empty;
    private string _Occ_Ther_Bol_2f = string.Empty;
    private string _Occ_Ther_prone = string.Empty;
    private string _Occ_Ther_kaye = string.Empty;
    private string _Occ_Ther_bol_swg = string.Empty;
    private string _Occ_Ther_splint = string.Empty;
    private string _Occ_Ther_cut_out = string.Empty;
    private string _Occ_Ther_squ_toy = string.Empty;
    private string _Occ_Ther_sft_toy = string.Empty;
    private string _Occ_Ther_peg_brd = string.Empty;
    private string _Occ_Ther_gait = string.Empty;
    private string _Occ_Ther_plast_sp = string.Empty;
    private string _Occ_Ther_stain_steel = string.Empty;
    private string _Occ_Ther_led_lght = string.Empty;
    private string _Occ_Ther_row_mach = string.Empty;
    private string _Occ_Ther_shld_wheel = string.Empty;
    private string _Occ_Ther_cer_pal = string.Empty;
    private string _Occ_Ther_multi_act = string.Empty;
    private string _Occ_Ther_adl_brd_lock = string.Empty;
    private string _Occ_Ther_grip_ex = string.Empty;
    private string _Occ_Ther_pronat = string.Empty;
    private string _Occ_Ther_ank_exce = string.Empty;
    private string _Occ_Ther_post_trn = string.Empty;
    private string _Occ_Ther_wrt_roll = string.Empty;
    private string _Occ_Ther_ther_6f = string.Empty;
    private string _Occ_Ther_small_roll = string.Empty;
    private string _Occ_Ther_bal_brd = string.Empty;
    private string _Occ_Ther_tramp = string.Empty;
    private string _Occ_Ther_wood_ben = string.Empty;
    private string _Occ_Ther_spl_chair = string.Empty;
    private string _Occ_Ther_small_rat = string.Empty;
    private string _Occ_Ther_puj_bell = string.Empty;
    private string _Occ_Ther_thera_put = string.Empty;
    private string _Occ_Ther_ball_pool = string.Empty;
    private string _Occ_Ther_thick_hand = string.Empty;
    private string _Occ_Ther_plst_glss = string.Empty;
    private string _Occ_Ther_spot_cup = string.Empty;
    private string _Occ_Ther_bal_beam = string.Empty;
    private string _Occ_Ther_dex_ther = string.Empty;
    private string _Occ_Ther_sand_unt = string.Empty;
    private string _Occ_Ther_corner_chr = string.Empty;
    private string _Occ_Ther_adl_brd_button = string.Empty;
    private string _Occ_Ther_gym = string.Empty;
    private string _Occ_Ther_pyrd = string.Empty;
    private string _Occ_Ther_rpe_pull = string.Empty;
    private string _Occ_Ther_med_ball = string.Empty;
    private string _Occ_Ther_foot_rck = string.Empty;
    #endregion

    #region Physiotherapy
    private string _phy_phy_mat = string.Empty;
    private string _phy_wgt_jack = string.Empty;
    private string _phy_act_fun = string.Empty;
    private string _phy_squ_tble = string.Empty;
    private string _phy_trpd_dex = string.Empty;
    private string _phy_prll_ball = string.Empty;
    private string _phy_stand_frm = string.Empty;
    private string _phy_para_wax = string.Empty;
    private string _phy_wegt_buff = string.Empty;
    private string _phy_ladd_over = string.Empty;
    private string _phy_stat_cy = string.Empty;
    private string _phy_mar_wheel = string.Empty;
    private string _phy_bas_exc = string.Empty;
    private string _phy_wrt_hand = string.Empty;
    private string _phy_ank_exc = string.Empty;
    private string _phy_quad_exc = string.Empty;
    private string _phy_hot_cold = string.Empty;
    private string _phy_chir_dev = string.Empty;
    private string _phy_moto_int = string.Empty;
    private string _phy_int_lcd = string.Empty;
    private string _phy_ult_lcd = string.Empty;
    private string _phy_weg_blnk_2kg = string.Empty;
    private string _phy_small_roll_13_3 = string.Empty;
    private string _phy_vest_swg = string.Empty;
    private string _phy_stand_table = string.Empty;
    private string _phy_walk = string.Empty;
    private string _phy_cere = string.Empty;
    private string _phy_floor_sit = string.Empty;
    private string _phy_IR_UVR = string.Empty;
    private string _phy_mobi_stab = string.Empty;
    private string _phy_reci_pall = string.Empty;
    private string _phy_cont_pass = string.Empty;
    private string _phy_bas_equip = string.Empty;
    private string _phy_shld_exce = string.Empty;
    private string _phy_sup_exc = string.Empty;
    private string _phy_electr_mus = string.Empty;
    private string _phy_sand_bag = string.Empty;
    private string _phy_stan_sit = string.Empty;
    private string _phy_shrt_dial = string.Empty;
    private string _phy_moist_heat = string.Empty;
    private string _phy_laser_ther = string.Empty;
    private string _phy_contrat = string.Empty;
    #endregion

    #region Speech Therapy
    private string _Sph_Thry_sph_laug = string.Empty;
    private string _Sph_Thry_sph_thry_room = string.Empty;
    private string _Sph_Thry_room_shuld = string.Empty;
    private string _Sph_Thry_vaghmi = string.Empty;
    private string _Sph_Thry_spir = string.Empty;
    private string _Sph_Thry_electro = string.Empty;
    private string _Sph_Thry_dual_mir = string.Empty;
    private string _Sph_Thry_aud_mir = string.Empty;
    private string _Sph_Thry_toys_ess = string.Empty;
    private string _Sph_Thry_mirror = string.Empty;
    private string _Sph_Thry_flash_crd = string.Empty;
    private string _Sph_Thry_common = string.Empty;
    private string _Sph_Thry_toy_mat = string.Empty;
    private string _Sph_Thry_fing_pup = string.Empty;
    private string _Sph_Thry_pret_ply_kit = string.Empty;
    private string _Sph_Thry_prg_mont = string.Empty;
    private string _Sph_Thry_room_adq = string.Empty;
    private string _Sph_Thry_sund_proof = string.Empty;
    private string _Sph_Thry_syst_anly = string.Empty;
    private string _Sph_Thry_nasmo = string.Empty;
    private string _Sph_Thry_pit_pip = string.Empty;
    private string _Sph_Thry_lar_ther = string.Empty;
    private string _Sph_Thry_vide_rcrd = string.Empty;
    private string _Sph_Thry_ton_press = string.Empty;
    private string _Sph_Thry_torche = string.Empty;
    private string _Sph_Thry_pic_charts = string.Empty;
    private string _Sph_Thry_sound_make = string.Empty;
    private string _Sph_Thry_draw_sund = string.Empty;
    #endregion

    #region Special Education
    private string _spl_edu_pin_mirr = string.Empty;
    private string _spl_edu_led = string.Empty;
    private string _spl_edu_sund_act = string.Empty;
    private string _spl_edu_opt_fib = string.Empty;
    private string _spl_edu_blue_led_150 = string.Empty;
    private string _spl_edu_rotat_drum = string.Empty;
    private string _spl_edu_chime_frame = string.Empty;
    private string _spl_edu_bol_swg = string.Empty;
    private string _spl_edu_tyre_swing = string.Empty;
    private string _spl_edu_rhy_rock = string.Empty;
    private string _spl_edu_ball_pool = string.Empty;
    private string _spl_edu_bean_bag = string.Empty;
    private string _spl_edu_sim_puzzle = string.Empty;
    private string _spl_edu_chrt_fizzle = string.Empty;
    private string _spl_edu_ear_memory = string.Empty;
    private string _spl_edu_fire_ball = string.Empty;
    private string _spl_edu_led_bubb = string.Empty;
    private string _spl_edu_blue_led = string.Empty;
    private string _spl_edu_bubble_tub = string.Empty;
    private string _spl_edu_led_bubble = string.Empty;
    private string _spl_edu_mirror_chime = string.Empty;
    private string _spl_edu_plat_swing = string.Empty;
    private string _spl_edu_rope_lad = string.Empty;
    private string _spl_edu_bal_brds = string.Empty;
    private string _spl_edu_tune = string.Empty;
    private string _spl_edu_real_size = string.Empty;
    private string _spl_edu_build_blck = string.Empty;
    private string _spl_edu_good_habit = string.Empty;
    private string _spl_edu_stry_tell = string.Empty;
    #endregion

    #endregion

    #region PUBLIC PROPERTIES

    #region Occupational Therapy
    public string Occ_Ther_Thr_Ball
    {
        get { return _Occ_Ther_Thr_Ball; }
        set { _Occ_Ther_Thr_Ball = value; }
    }
    public string Occ_Ther_Bol_2f
    {
        get { return _Occ_Ther_Bol_2f; }
        set { _Occ_Ther_Bol_2f = value; }
    }
    public string Occ_Ther_prone
    {
        get { return _Occ_Ther_prone; }
        set { _Occ_Ther_prone = value; }
    }
    public string Occ_Ther_kaye
    {
        get { return _Occ_Ther_kaye; }
        set { _Occ_Ther_kaye = value; }
    }
    public string Occ_Ther_bol_swg
    {
        get { return _Occ_Ther_bol_swg; }
        set { _Occ_Ther_bol_swg = value; }
    }
    public string Occ_Ther_splint
    {
        get { return _Occ_Ther_splint; }
        set { _Occ_Ther_splint = value; }
    }
    public string Occ_Ther_cut_out
    {
        get { return _Occ_Ther_cut_out; }
        set { _Occ_Ther_cut_out = value; }
    }
    public string Occ_Ther_squ_toy
    {
        get { return _Occ_Ther_squ_toy; }
        set { _Occ_Ther_squ_toy = value; }
    }
    public string Occ_Ther_sft_toy
    {
        get { return _Occ_Ther_sft_toy; }
        set { _Occ_Ther_sft_toy = value; }
    }
    public string Occ_Ther_peg_brd
    {
        get { return _Occ_Ther_peg_brd; }
        set { _Occ_Ther_peg_brd = value; }
    }
    public string Occ_Ther_gait
    {
        get { return _Occ_Ther_gait; }
        set { _Occ_Ther_gait = value; }
    }
    public string Occ_Ther_plast_sp
    {
        get { return _Occ_Ther_plast_sp; }
        set { _Occ_Ther_plast_sp = value; }
    }
    public string Occ_Ther_stain_steel
    {
        get { return _Occ_Ther_stain_steel; }
        set { _Occ_Ther_stain_steel = value; }
    }
    public string Occ_Ther_led_lght
    {
        get { return _Occ_Ther_led_lght; }
        set { _Occ_Ther_led_lght = value; }
    }
    public string Occ_Ther_row_mach
    {
        get { return _Occ_Ther_row_mach; }
        set { _Occ_Ther_row_mach = value; }
    }
    public string Occ_Ther_shld_wheel
    {
        get { return _Occ_Ther_shld_wheel; }
        set { _Occ_Ther_shld_wheel = value; }
    }
    public string Occ_Ther_cer_pal
    {
        get { return _Occ_Ther_cer_pal; }
        set { _Occ_Ther_cer_pal = value; }
    }
    public string Occ_Ther_multi_act
    {
        get { return _Occ_Ther_multi_act; }
        set { _Occ_Ther_multi_act = value; }
    }
    public string Occ_Ther_adl_brd_lock
    {
        get { return _Occ_Ther_adl_brd_lock; }
        set { _Occ_Ther_adl_brd_lock = value; }
    }
    public string Occ_Ther_grip_ex
    {
        get { return _Occ_Ther_grip_ex; }
        set { _Occ_Ther_grip_ex = value; }
    }
    public string Occ_Ther_pronat
    {
        get { return _Occ_Ther_pronat; }
        set { _Occ_Ther_pronat = value; }
    }
    public string Occ_Ther_ank_exce
    {
        get { return _Occ_Ther_ank_exce; }
        set { _Occ_Ther_ank_exce = value; }
    }
    public string Occ_Ther_post_trn
    {
        get { return _Occ_Ther_post_trn; }
        set { _Occ_Ther_post_trn = value; }
    }
    public string Occ_Ther_wrt_roll
    {
        get { return _Occ_Ther_wrt_roll; }
        set { _Occ_Ther_wrt_roll = value; }
    }
    public string Occ_Ther_ther_6f
    {
        get { return _Occ_Ther_ther_6f; }
        set { _Occ_Ther_ther_6f = value; }
    }
    public string Occ_Ther_small_roll
    {
        get { return _Occ_Ther_small_roll; }
        set { _Occ_Ther_small_roll = value; }
    }
    public string Occ_Ther_bal_brd
    {
        get { return _Occ_Ther_bal_brd; }
        set { _Occ_Ther_bal_brd = value; }
    }
    public string Occ_Ther_tramp
    {
        get { return _Occ_Ther_tramp; }
        set { _Occ_Ther_tramp = value; }
    }
    public string Occ_Ther_wood_ben
    {
        get { return _Occ_Ther_wood_ben; }
        set { _Occ_Ther_wood_ben = value; }
    }
    public string Occ_Ther_spl_chair
    {
        get { return _Occ_Ther_spl_chair; }
        set { _Occ_Ther_spl_chair = value; }
    }
    public string Occ_Ther_small_rat
    {
        get { return _Occ_Ther_small_rat; }
        set { _Occ_Ther_small_rat = value; }
    }
    public string Occ_Ther_puj_bell
    {
        get { return _Occ_Ther_puj_bell; }
        set { _Occ_Ther_puj_bell = value; }
    }
    public string Occ_Ther_thera_put
    {
        get { return _Occ_Ther_thera_put; }
        set { _Occ_Ther_thera_put = value; }
    }
    public string Occ_Ther_ball_pool
    {
        get { return _Occ_Ther_ball_pool; }
        set { _Occ_Ther_ball_pool = value; }
    }
    public string Occ_Ther_thick_hand
    {
        get { return _Occ_Ther_thick_hand; }
        set { _Occ_Ther_thick_hand = value; }
    }
    public string Occ_Ther_plst_glss
    {
        get { return _Occ_Ther_plst_glss; }
        set { _Occ_Ther_plst_glss = value; }
    }
    public string Occ_Ther_spot_cup
    {
        get { return _Occ_Ther_spot_cup; }
        set { _Occ_Ther_spot_cup = value; }
    }
    public string Occ_Ther_bal_beam
    {
        get { return _Occ_Ther_bal_beam; }
        set { _Occ_Ther_bal_beam = value; }
    }
    public string Occ_Ther_dex_ther
    {
        get { return _Occ_Ther_dex_ther; }
        set { _Occ_Ther_dex_ther = value; }
    }
    public string Occ_Ther_sand_unt
    {
        get { return _Occ_Ther_sand_unt; }
        set { _Occ_Ther_sand_unt = value; }
    }
    public string Occ_Ther_corner_chr
    {
        get { return _Occ_Ther_corner_chr; }
        set { _Occ_Ther_corner_chr = value; }
    }
    public string Occ_Ther_adl_brd_button
    {
        get { return _Occ_Ther_adl_brd_button; }
        set { _Occ_Ther_adl_brd_button = value; }
    }
    public string Occ_Ther_gym
    {
        get { return _Occ_Ther_gym; }
        set { _Occ_Ther_gym = value; }
    }
    public string Occ_Ther_pyrd
    {
        get { return _Occ_Ther_pyrd; }
        set { _Occ_Ther_pyrd = value; }
    }
    public string Occ_Ther_rpe_pull
    {
        get { return _Occ_Ther_rpe_pull; }
        set { _Occ_Ther_rpe_pull = value; }
    }
    public string Occ_Ther_med_ball
    {
        get { return _Occ_Ther_med_ball; }
        set { _Occ_Ther_med_ball = value; }
    }
    public string Occ_Ther_foot_rck
    {
        get { return _Occ_Ther_foot_rck; }
        set { _Occ_Ther_foot_rck = value; }
    }
    #endregion

    #region Physiotherapy
    public string phy_phy_mat
    {
        get { return _phy_phy_mat; }
        set { _phy_phy_mat = value; }
    }
    public string phy_wgt_jack
    {
        get { return _phy_wgt_jack; }
        set { _phy_wgt_jack = value; }
    }
    public string phy_act_fun
    {
        get { return _phy_act_fun; }
        set { _phy_act_fun = value; }
    }
    public string phy_squ_tble
    {
        get { return _phy_squ_tble; }
        set { _phy_squ_tble = value; }
    }
    public string phy_trpd_dex
    {
        get { return _phy_trpd_dex; }
        set { _phy_trpd_dex = value; }
    }
    public string phy_prll_ball
    {
        get { return _phy_prll_ball; }
        set { _phy_prll_ball = value; }
    }
    public string phy_stand_frm
    {
        get { return _phy_stand_frm; }
        set { _phy_stand_frm = value; }
    }
    public string phy_para_wax
    {
        get { return _phy_para_wax; }
        set { _phy_para_wax = value; }
    }
    public string phy_wegt_buff
    {
        get { return _phy_wegt_buff; }
        set { _phy_wegt_buff = value; }
    }
    public string phy_ladd_over
    {
        get { return _phy_ladd_over; }
        set { _phy_ladd_over = value; }
    }
    public string phy_stat_cy
    {
        get { return _phy_stat_cy; }
        set { _phy_stat_cy = value; }
    }
    public string phy_mar_wheel
    {
        get { return _phy_mar_wheel; }
        set { _phy_mar_wheel = value; }
    }
    public string phy_bas_exc
    {
        get { return _phy_bas_exc; }
        set { _phy_bas_exc = value; }
    }
    public string phy_wrt_hand
    {
        get { return _phy_wrt_hand; }
        set { _phy_wrt_hand = value; }
    }
    public string phy_ank_exc
    {
        get { return _phy_ank_exc; }
        set { _phy_ank_exc = value; }
    }
    public string phy_quad_exc
    {
        get { return _phy_quad_exc; }
        set { _phy_quad_exc = value; }
    }
    public string phy_hot_cold
    {
        get { return _phy_hot_cold; }
        set { _phy_hot_cold = value; }
    }
    public string phy_chir_dev
    {
        get { return _phy_chir_dev; }
        set { _phy_chir_dev = value; }
    }
    public string phy_moto_int
    {
        get { return _phy_moto_int; }
        set { _phy_moto_int = value; }
    }
    public string phy_int_lcd
    {
        get { return _phy_int_lcd; }
        set { _phy_int_lcd = value; }
    }
    public string phy_ult_lcd
    {
        get { return _phy_ult_lcd; }
        set { _phy_ult_lcd = value; }
    }
    public string phy_weg_blnk_2kg
    {
        get { return _phy_weg_blnk_2kg; }
        set { _phy_weg_blnk_2kg = value; }
    }
    public string phy_small_roll_13_3
    {
        get { return _phy_small_roll_13_3; }
        set { _phy_small_roll_13_3 = value; }
    }
    public string phy_vest_swg
    {
        get { return _phy_vest_swg; }
        set { _phy_vest_swg = value; }
    }
    public string phy_stand_table
    {
        get { return _phy_stand_table; }
        set { _phy_stand_table = value; }
    }
    public string phy_walk
    {
        get { return _phy_walk; }
        set { _phy_walk = value; }
    }
    public string phy_cere
    {
        get { return _phy_cere; }
        set { _phy_cere = value; }
    }
    public string phy_floor_sit
    {
        get { return _phy_floor_sit; }
        set { _phy_floor_sit = value; }
    }
    public string phy_IR_UVR
    {
        get { return _phy_IR_UVR; }
        set { _phy_IR_UVR = value; }
    }
    public string phy_mobi_stab
    {
        get { return _phy_mobi_stab; }
        set { _phy_mobi_stab = value; }
    }
    public string phy_reci_pall
    {
        get { return _phy_reci_pall; }
        set { _phy_reci_pall = value; }
    }
    public string phy_cont_pass
    {
        get { return _phy_cont_pass; }
        set { _phy_cont_pass = value; }
    }
    public string phy_bas_equip
    {
        get { return _phy_bas_equip; }
        set { _phy_bas_equip = value; }
    }
    public string phy_shld_exce
    {
        get { return _phy_shld_exce; }
        set { _phy_shld_exce = value; }
    }
    public string phy_sup_exc
    {
        get { return _phy_sup_exc; }
        set { _phy_sup_exc = value; }
    }
    public string phy_electr_mus
    {
        get { return _phy_electr_mus; }
        set { _phy_electr_mus = value; }
    }
    public string phy_sand_bag
    {
        get { return _phy_sand_bag; }
        set { _phy_sand_bag = value; }
    }
    public string phy_stan_sit
    {
        get { return _phy_stan_sit; }
        set { _phy_stan_sit = value; }
    }
    public string phy_shrt_dial
    {
        get { return _phy_shrt_dial; }
        set { _phy_shrt_dial = value; }
    }
    public string phy_moist_heat
    {
        get { return _phy_moist_heat; }
        set { _phy_moist_heat = value; }
    }
    public string phy_laser_ther
    {
        get { return _phy_laser_ther; }
        set { _phy_laser_ther = value; }
    }
    public string phy_contrat
    {
        get { return _phy_contrat; }
        set { _phy_contrat = value; }
    }
    #endregion

    #region Speech Therapy
    public string Sph_Thry_sph_laug
    {
        get { return _Sph_Thry_sph_laug; }
        set { _Sph_Thry_sph_laug = value; }
    }
    public string Sph_Thry_sph_thry_room
    {
        get { return _Sph_Thry_sph_thry_room; }
        set { _Sph_Thry_sph_thry_room = value; }
    }
    public string Sph_Thry_room_shuld
    {
        get { return _Sph_Thry_room_shuld; }
        set { _Sph_Thry_room_shuld = value; }
    }
    public string Sph_Thry_vaghmi
    {
        get { return _Sph_Thry_vaghmi; }
        set { _Sph_Thry_vaghmi = value; }
    }
    public string Sph_Thry_spir
    {
        get { return _Sph_Thry_spir; }
        set { _Sph_Thry_spir = value; }
    }
    public string Sph_Thry_electro
    {
        get { return _Sph_Thry_electro; }
        set { _Sph_Thry_electro = value; }
    }
    public string Sph_Thry_dual_mir
    {
        get { return _Sph_Thry_dual_mir; }
        set { _Sph_Thry_dual_mir = value; }
    }
    public string Sph_Thry_aud_mir
    {
        get { return _Sph_Thry_aud_mir; }
        set { _Sph_Thry_aud_mir = value; }
    }
    public string Sph_Thry_toys_ess
    {
        get { return _Sph_Thry_toys_ess; }
        set { _Sph_Thry_toys_ess = value; }
    }
    public string Sph_Thry_mirror
    {
        get { return _Sph_Thry_mirror; }
        set { _Sph_Thry_mirror = value; }
    }
    public string Sph_Thry_flash_crd
    {
        get { return _Sph_Thry_flash_crd; }
        set { _Sph_Thry_flash_crd = value; }
    }
    public string Sph_Thry_common
    {
        get { return _Sph_Thry_common; }
        set { _Sph_Thry_common = value; }
    }
    public string Sph_Thry_toy_mat
    {
        get { return _Sph_Thry_toy_mat; }
        set { _Sph_Thry_toy_mat = value; }
    }
    public string Sph_Thry_fing_pup
    {
        get { return _Sph_Thry_fing_pup; }
        set { _Sph_Thry_fing_pup = value; }
    }
    public string Sph_Thry_pret_ply_kit
    {
        get { return _Sph_Thry_pret_ply_kit; }
        set { _Sph_Thry_pret_ply_kit = value; }
    }
    public string Sph_Thry_prg_mont
    {
        get { return _Sph_Thry_prg_mont; }
        set { _Sph_Thry_prg_mont = value; }
    }
    public string Sph_Thry_room_adq
    {
        get { return _Sph_Thry_room_adq; }
        set { _Sph_Thry_room_adq = value; }
    }
    public string Sph_Thry_sund_proof
    {
        get { return _Sph_Thry_sund_proof; }
        set { _Sph_Thry_sund_proof = value; }
    }
    public string Sph_Thry_syst_anly
    {
        get { return _Sph_Thry_syst_anly; }
        set { _Sph_Thry_syst_anly = value; }
    }
    public string Sph_Thry_nasmo
    {
        get { return _Sph_Thry_nasmo; }
        set { _Sph_Thry_nasmo = value; }
    }
    public string Sph_Thry_pit_pip
    {
        get { return _Sph_Thry_pit_pip; }
        set { _Sph_Thry_pit_pip = value; }
    }
    public string Sph_Thry_lar_ther
    {
        get { return _Sph_Thry_lar_ther; }
        set { _Sph_Thry_lar_ther = value; }
    }
    public string Sph_Thry_vide_rcrd
    {
        get { return _Sph_Thry_vide_rcrd; }
        set { _Sph_Thry_vide_rcrd = value; }
    }
    public string Sph_Thry_ton_press
    {
        get { return _Sph_Thry_ton_press; }
        set { _Sph_Thry_ton_press = value; }
    }
    public string Sph_Thry_torche
    {
        get { return _Sph_Thry_torche; }
        set { _Sph_Thry_torche = value; }
    }
    public string Sph_Thry_pic_charts
    {
        get { return _Sph_Thry_pic_charts; }
        set { _Sph_Thry_pic_charts = value; }
    }
    public string Sph_Thry_sound_make
    {
        get { return _Sph_Thry_sound_make; }
        set { _Sph_Thry_sound_make = value; }
    }
    public string Sph_Thry_draw_sund
    {
        get { return _Sph_Thry_draw_sund; }
        set { _Sph_Thry_draw_sund = value; }
    }
    #endregion

    #region Special Education
    public string spl_edu_pin_mirr
    {
        get { return _spl_edu_pin_mirr; }
        set { _spl_edu_pin_mirr = value; }
    }
    public string spl_edu_led
    {
        get { return _spl_edu_led; }
        set { _spl_edu_led = value; }
    }
    public string spl_edu_sund_act
    {
        get { return _spl_edu_sund_act; }
        set { _spl_edu_sund_act = value; }
    }
    public string spl_edu_opt_fib
    {
        get { return _spl_edu_opt_fib; }
        set { _spl_edu_opt_fib = value; }
    }
    public string spl_edu_blue_led_150
    {
        get { return _spl_edu_blue_led_150; }
        set { _spl_edu_blue_led_150 = value; }
    }
    public string spl_edu_rotat_drum
    {
        get { return _spl_edu_rotat_drum; }
        set { _spl_edu_rotat_drum = value; }
    }
    public string spl_edu_chime_frame
    {
        get { return _spl_edu_chime_frame; }
        set { _spl_edu_chime_frame = value; }
    }
    public string spl_edu_bol_swg
    {
        get { return _spl_edu_bol_swg; }
        set { _spl_edu_bol_swg = value; }
    }
    public string spl_edu_tyre_swing
    {
        get { return _spl_edu_tyre_swing; }
        set { _spl_edu_tyre_swing = value; }
    }
    public string spl_edu_rhy_rock
    {
        get { return _spl_edu_rhy_rock; }
        set { _spl_edu_rhy_rock = value; }
    }
    public string spl_edu_ball_pool
    {
        get { return _spl_edu_ball_pool; }
        set { _spl_edu_ball_pool = value; }
    }
    public string spl_edu_bean_bag
    {
        get { return _spl_edu_bean_bag; }
        set { _spl_edu_bean_bag = value; }
    }
    public string spl_edu_sim_puzzle
    {
        get { return _spl_edu_sim_puzzle; }
        set { _spl_edu_sim_puzzle = value; }
    }
    public string spl_edu_chrt_fizzle
    {
        get { return _spl_edu_chrt_fizzle; }
        set { _spl_edu_chrt_fizzle = value; }
    }
    public string spl_edu_ear_memory
    {
        get { return _spl_edu_ear_memory; }
        set { _spl_edu_ear_memory = value; }
    }
    public string spl_edu_fire_ball
    {
        get { return _spl_edu_fire_ball; }
        set { _spl_edu_fire_ball = value; }
    }
    public string spl_edu_led_bubb
    {
        get { return _spl_edu_led_bubb; }
        set { _spl_edu_led_bubb = value; }
    }
    public string spl_edu_blue_led
    {
        get { return _spl_edu_blue_led; }
        set { _spl_edu_blue_led = value; }
    }
    public string spl_edu_bubble_tub
    {
        get { return _spl_edu_bubble_tub; }
        set { _spl_edu_bubble_tub = value; }
    }
    public string spl_edu_led_bubble
    {
        get { return _spl_edu_led_bubble; }
        set { _spl_edu_led_bubble = value; }
    }
    public string spl_edu_mirror_chime
    {
        get { return _spl_edu_mirror_chime; }
        set { _spl_edu_mirror_chime = value; }
    }
    public string spl_edu_plat_swing
    {
        get { return _spl_edu_plat_swing; }
        set { _spl_edu_plat_swing = value; }
    }
    public string spl_edu_rope_lad
    {
        get { return _spl_edu_rope_lad; }
        set { _spl_edu_rope_lad = value; }
    }
    public string spl_edu_bal_brds
    {
        get { return _spl_edu_bal_brds; }
        set { _spl_edu_bal_brds = value; }
    }
    public string spl_edu_tune
    {
        get { return _spl_edu_tune; }
        set { _spl_edu_tune = value; }
    }
    public string spl_edu_real_size
    {
        get { return _spl_edu_real_size; }
        set { _spl_edu_real_size = value; }
    }
    public string spl_edu_build_blck
    {
        get { return _spl_edu_build_blck; }
        set { _spl_edu_build_blck = value; }
    }
    public string spl_edu_good_habit
    {
        get { return _spl_edu_good_habit; }
        set { _spl_edu_good_habit = value; }
    }
    public string spl_edu_stry_tell
    {
        get { return _spl_edu_stry_tell; }
        set { _spl_edu_stry_tell = value; }
    }
    #endregion
    public string refno { get; set; }
    public string hid { get; set; }
    #endregion
}
public class HospEmpanelRehab3BO
{
    #region CONSTRUCTOR
    public HospEmpanelRehab3BO()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PRIVATE VARIABLE

    #region Play Area
    private string _ply_area_out = string.Empty;
    private string _ply_area_slid = string.Empty;
    private string _ply_area_tunn = string.Empty;
    private string _ply_area_othr_toy = string.Empty;
    private string _ply_area_wall_mount = string.Empty;
    private string _ply_area_wall_test = string.Empty;
    private string _ply_area_diff_sund = string.Empty;
    private string _ply_area_crawl = string.Empty;
    private string _ply_area_floor = string.Empty;
    private string _ply_area_magic = string.Empty;
    private string _ply_area_skit = string.Empty;
    private string _ply_area_swig = string.Empty;
    private string _ply_area_see = string.Empty;
    private string _ply_area_tric = string.Empty;
    private string _ply_area_ply_indoor = string.Empty;
    private string _ply_area_wall_color = string.Empty;
    private string _ply_area_abacus = string.Empty;
    private string _ply_area_ball_pool = string.Empty;
    private string _ply_area_stand_frame = string.Empty;
    private string _ply_area_kid_tricy = string.Empty;
    private string _ply_area_inter_lock = string.Empty;
    private string _ply_area_facemask = string.Empty;

    #endregion

    #region CMCHIS EMPANELLED CENTRE SPECIFIC REQUIREMENTS
    private string _cmchis_empan_desk = string.Empty;
    private string _cmchis_empan_scan = string.Empty;
    private string _cmchis_empan_station = string.Empty;
    private string _cmchis_empan_poll_cer = string.Empty;
    private string _cmchis_empan_othr_stat = string.Empty;
    private string _cmchis_empan_comp_int = string.Empty;
    private string _cmchis_empan_bio_device = string.Empty;
    private string _cmchis_empan_bulid_plan = string.Empty;
    private string _cmchis_empan_lift = string.Empty;

    #endregion

    #endregion

    #region PUBLIC PROPERTIES

    #region Play Area
    public string ply_area_out
    {
        get { return _ply_area_out; }
        set { _ply_area_out = value; }
    }
    public string ply_area_slid
    {
        get { return _ply_area_slid; }
        set { _ply_area_slid = value; }
    }
    public string ply_area_tunn
    {
        get { return _ply_area_tunn; }
        set { _ply_area_tunn = value; }
    }
    public string ply_area_othr_toy
    {
        get { return _ply_area_othr_toy; }
        set { _ply_area_othr_toy = value; }
    }
    public string ply_area_wall_mount
    {
        get { return _ply_area_wall_mount; }
        set { _ply_area_wall_mount = value; }
    }
    public string ply_area_wall_test
    {
        get { return _ply_area_wall_test; }
        set { _ply_area_wall_test = value; }
    }
    public string ply_area_diff_sund
    {
        get { return _ply_area_diff_sund; }
        set { _ply_area_diff_sund = value; }
    }
    public string ply_area_crawl
    {
        get { return _ply_area_crawl; }
        set { _ply_area_crawl = value; }
    }
    public string ply_area_floor
    {
        get { return _ply_area_floor; }
        set { _ply_area_floor = value; }
    }
    public string ply_area_magic
    {
        get { return _ply_area_magic; }
        set { _ply_area_magic = value; }
    }
    public string ply_area_skit
    {
        get { return _ply_area_skit; }
        set { _ply_area_skit = value; }
    }
    public string ply_area_swig
    {
        get { return _ply_area_swig; }
        set { _ply_area_swig = value; }
    }
    public string ply_area_see
    {
        get { return _ply_area_see; }
        set { _ply_area_see = value; }
    }
    public string ply_area_tric
    {
        get { return _ply_area_tric; }
        set { _ply_area_tric = value; }
    }
    public string ply_area_ply_indoor
    {
        get { return _ply_area_ply_indoor; }
        set { _ply_area_ply_indoor = value; }
    }
    public string ply_area_wall_color
    {
        get { return _ply_area_wall_color; }
        set { _ply_area_wall_color = value; }
    }
    public string ply_area_abacus
    {
        get { return _ply_area_abacus; }
        set { _ply_area_abacus = value; }
    }
    public string ply_area_ball_pool
    {
        get { return _ply_area_ball_pool; }
        set { _ply_area_ball_pool = value; }
    }
    public string ply_area_stand_frame
    {
        get { return _ply_area_stand_frame; }
        set { _ply_area_stand_frame = value; }
    }
    public string ply_area_kid_tricy
    {
        get { return _ply_area_kid_tricy; }
        set { _ply_area_kid_tricy = value; }
    }
    public string ply_area_inter_lock
    {
        get { return _ply_area_inter_lock; }
        set { _ply_area_inter_lock = value; }
    }
    public string ply_area_facemask
    {
        get { return _ply_area_facemask; }
        set { _ply_area_facemask = value; }
    }
    #endregion

    #region CMCHIS EMPANELLED CENTRE SPECIFIC REQUIREMENTS
    public string cmchis_empan_desk
    {
        get { return _cmchis_empan_desk; }
        set { _cmchis_empan_desk = value; }
    }
    public string cmchis_empan_scan
    {
        get { return _cmchis_empan_scan; }
        set { _cmchis_empan_scan = value; }
    }
    public string cmchis_empan_station
    {
        get { return _cmchis_empan_station; }
        set { _cmchis_empan_station = value; }
    }
    public string cmchis_empan_poll_cer
    {
        get { return _cmchis_empan_poll_cer; }
        set { _cmchis_empan_poll_cer = value; }
    }
    public string cmchis_empan_othr_stat
    {
        get { return _cmchis_empan_othr_stat; }
        set { _cmchis_empan_othr_stat = value; }
    }
    public string cmchis_empan_comp_int
    {
        get { return _cmchis_empan_comp_int; }
        set { _cmchis_empan_comp_int = value; }
    }
    public string cmchis_empan_bio_device
    {
        get { return _cmchis_empan_bio_device; }
        set { _cmchis_empan_bio_device = value; }
    }
    public string cmchis_empan_bulid_plan
    {
        get { return _cmchis_empan_bulid_plan; }
        set { _cmchis_empan_bulid_plan = value; }
    }
    public string cmchis_empan_lift
    {
        get { return _cmchis_empan_lift; }
        set { _cmchis_empan_lift = value; }
    }
    public string refno { get; set; }
    public string hid { get; set; }

    #endregion

    #endregion
}