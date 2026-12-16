import React from 'react';
import ReactDOM from 'react-dom/client';
import { CssBaseline, ThemeProvider, createTheme } from '@mui/material';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { BrowserRouter } from 'react-router-dom';
import { AuthProvider } from './auth';
import App from './App';
import './styles.css';
import './responsive.css';

const theme=createTheme({palette:{mode:'light',primary:{main:'#176b59',dark:'#105647',light:'#e5f2ed'},secondary:{main:'#d98761'},background:{default:'#f6f7f5',paper:'#fff'},text:{primary:'#202b29',secondary:'#687572'},success:{main:'#2d8068'},warning:{main:'#d39a43'},error:{main:'#c5574e'}},typography:{fontFamily:'DM Sans, sans-serif',h1:{fontFamily:'Manrope, sans-serif',fontWeight:800},h2:{fontFamily:'Manrope, sans-serif',fontWeight:800},h3:{fontFamily:'Manrope, sans-serif',fontWeight:800},h4:{fontFamily:'Manrope, sans-serif',fontWeight:800},h5:{fontFamily:'Manrope, sans-serif',fontWeight:800},h6:{fontFamily:'Manrope, sans-serif',fontWeight:800},button:{textTransform:'none',fontWeight:700}},shape:{borderRadius:14},components:{MuiCard:{styleOverrides:{root:{border:'1px solid #e8ece8',boxShadow:'0 2px 10px rgba(30,55,47,.035)'}}},MuiButton:{styleOverrides:{root:{borderRadius:10,padding:'9px 16px'}}},MuiOutlinedInput:{styleOverrides:{root:{borderRadius:10}}},MuiTableCell:{styleOverrides:{head:{fontWeight:700,color:'#65716e',background:'#fafbf9'}}}}});
const queryClient=new QueryClient({defaultOptions:{queries:{retry:1,staleTime:60_000,gcTime:30*60*1000,refetchOnWindowFocus:false}}});
ReactDOM.createRoot(document.getElementById('root')!).render(<React.StrictMode><ThemeProvider theme={theme}><CssBaseline/><QueryClientProvider client={queryClient}><BrowserRouter><AuthProvider><App/></AuthProvider></BrowserRouter></QueryClientProvider></ThemeProvider></React.StrictMode>);
